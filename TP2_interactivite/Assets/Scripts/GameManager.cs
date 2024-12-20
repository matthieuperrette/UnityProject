using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject UiGame;
    public InputManager inputManager;
    public GameObject winerJ1, winerJ2, endPanel;
    public float time = 0;
    public Text timerJ1,timerJ2;
    private bool j1finish, j2finish;
    // Start is called before the first frame update
    
    public Rigidbody2D player1Rb;
    public Rigidbody2D player2Rb;
    public bool isDashingJ1 = false;
    public bool isDashingJ2 = false;
    public float moveSpeed = 5f;
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f;
    public float dashTime = 0f;
    public float jumpForce = 10f;
    public Target target;
    private bool gameOver  ;
    public Animator animator1;
    public Animator animator2;
    private bool isIntenseMusicPlaying = false;
    private float targetHeight;
    private float halfwayHeight;
    public GameObject seekerSpawn;  
    public Transform spawnPosition1, spawnPosition2;
    public AudioManager audioManager;
    public static GameManager Instance { get; private set; }
    private void Awake() 
    { 
        // If there is an instance, and it's not me, delete myself.
    
        if (Instance != null && Instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            Instance = this; 
        } 
    }
    void Start()
    {
       
        Time.timeScale = 1;
        timerJ1.text = "00:00";
        timerJ2.text = "00:00";
        winerJ1.SetActive(false);
        winerJ2.SetActive(false);
        endPanel.SetActive(false);
        gameOver = false;
        
        animator1= player1Rb.GetComponent<Animator>();
        animator2= player2Rb.GetComponent<Animator>();
        
        targetHeight = target.transform.position.y;
        halfwayHeight = targetHeight * 0.5f;
         
       
        StartSpawningCycle();
        print("bot value is"+  StaticInfos.IA);
    }
    
    public void SpawnSeeker(Transform _position)
    {
        if (seekerSpawn != null && StaticInfos.IA != 0)
        {
             
            Instantiate(seekerSpawn, _position.position, Quaternion.identity);
            
            Debug.Log($"Object spawned at {_position}");
         
                audioManager.PlayJingleAtPosition("SpawnJingle", _position.position);
             
        }
        else
        {
            Debug.Log("Prefab non assigné !");
        }
    }
    // ReSharper disable Unity.PerformanceAnalysis
    private void finish(int joueur)
    {
        audioManager.PlaySound("Win");
        if (joueur == 0)
        {
            winerJ1.SetActive(true);
            j1finish = true;
         
            Debug.Log("Joueur 1 a gagné");
        }
        if (joueur == 1)
        {
            winerJ2.SetActive(true);
            j2finish = true;
            Debug.Log("Joueur 2 a gagné");
        }

        if (joueur == 2)
        {
            Debug.Log("Les Seekers ont gagné !");
            endPanel.SetActive(true);
            Time.timeScale = 0;  
        }

        gameOver = true;
        print("Fin de la partie");
        endPanel.SetActive(true);
        Time.timeScale = 0;
        ChangeGameState(AudioManager.GameState.Menu);
    }
    public void ChangeGameState(AudioManager.GameState newState)
    {
        Debug.Log($"Changement d'état vers {newState}");
        audioManager.PlayMusicByState(newState);
    }
    public void StartSpawningCycle()
    {
        StartCoroutine(SpawnCycle());
    }

    private IEnumerator SpawnCycle()
    {
        while (!gameOver) // Continue jusqu'à la victoire ou défaite
        {
            // 1. Spawn IA1
            SpawnSeeker(spawnPosition1);
            Debug.Log("IA1 spawnée à " + Time.time + "s");

           
            yield return new WaitForSeconds(6f);

            // 2. Spawn IA2
            SpawnSeeker(spawnPosition2); 
            Debug.Log("IA2 spawnée à " + Time.time + "s");

           
            yield return new WaitForSeconds(6f);
        }

        Debug.Log("Le cycle de spawn est terminé !");
    }
    
    // Update is called once per frame
    void FixedUpdate()
    {
        time += Time.deltaTime;
        if(!j1finish)
            timerJ1.text = time.ToString("00:00");
        if(!j2finish)
            timerJ2.text = time.ToString("00:00");

        if (target.playersOnTarget.Count>0   )
        {
            Debug.Log(target.playersOnTarget.Count);
            if (target.playersOnTarget[0].CompareTag("player1"))
            {
                finish(0);
            }
            if (target.playersOnTarget[0].CompareTag("player2"))
            {
                finish(1);
            }
        }

        if (target.seekerOnTarget.Count==3)
        {
            finish(2);
        }
        
        if (Mathf.Abs(player1Rb.velocity.x) < 0.01f)
        {
            animator1.SetFloat("Speed", 0);
        }

        if (Mathf.Abs(player2Rb.velocity.x) < 0.01f)
        {
            animator2.SetFloat("Speed", 0);
        }
        
        if (Mathf.Abs(player1Rb.velocity.y) > 1.01f)
        {
            animator1.SetBool("IsJumping", false);
        }

        if (Mathf.Abs(player2Rb.velocity.y) < 1.01f)
        {
            animator2.SetBool("IsJumping", false);
        }
    
        //inputManager.ReassignManette(0, true); // change le joueur manette / clavier
        
        if (!isIntenseMusicPlaying && (player1Rb.position.y >= halfwayHeight || player2Rb.position.y >= halfwayHeight))
        {
            isIntenseMusicPlaying = true; // Marque que la musique intense est en cours
            audioManager.PlayMusicByState(AudioManager.GameState.GameplayIntense);
        }
        // Vérification pour revenir à la musique chill
        else if (isIntenseMusicPlaying && (player1Rb.position.y < halfwayHeight && player2Rb.position.y < halfwayHeight))
        {
            isIntenseMusicPlaying = false; // Marque que la musique chill est en cours
            audioManager.PlayMusicByState(AudioManager.GameState.GameplayCalm);
             
        }
         
        
        
        //utilisation de l'input manager pour le joueur 0
        if(inputManager.isPressed(0, Actions.Jump))
        {
            print("Jump 1");
            
            Jump(player1Rb);
        }
        // condition du dash 
     
        
        if (inputManager.isPressed(0, Actions.Dash) && dashTime <= 0f && !isDashingJ1)
        {
           
              print("Dash 1");
                dashTime = dashDuration;
                Dash(player1Rb, inputManager.isPressed(0,Actions.Right)? 1:-1, ref isDashingJ1) ;
                
            
        }
            


        if (inputManager.isPressed(0, Actions.Left))
        {
             print("Left 1");
             MoveLeft(player1Rb);
        }

        if (inputManager.isPressed(0, Actions.Right))
        { 
            print("Right 1");
            MoveRight(player1Rb);
        }
           

        if (inputManager.isPressed(0, Actions.Escape))
        {
            print("Echape 1");
            Time.timeScale = 0;
            pauseMenu.SetActive(true);
            //UiGame.SetActive(false);
            EventSystem.current.SetSelectedGameObject(null);
        }


        if (inputManager.isPressed(1, Actions.Jump))
        {
             print("Jump 2");
             
             Jump(player2Rb);
             
        }


        if (inputManager.isPressed(1, Actions.Dash) && dashTime <= 0f && !isDashingJ2)
        {
           
            print("Dash 1");
            dashTime = dashDuration;
            Dash(player1Rb, inputManager.isPressed(0,Actions.Right)? 1:-1, ref isDashingJ2 ) ;
                
            
        }


        if (inputManager.isPressed(1, Actions.Left))
        {
              print("Left 2");
              MoveLeft(player2Rb);
        }


        if (inputManager.isPressed(1, Actions.Right))
        {
                 print("Right 2");
                 MoveRight(player2Rb);
        }
       

        if (inputManager.isPressed(1, Actions.Escape))
        {
            print("Echape 2");
            Time.timeScale = 0;
            pauseMenu.SetActive(true);
            //UiGame.SetActive(false);
            EventSystem.current.SetSelectedGameObject(null);
        }
            
        
    }

   
    void MoveLeft(Rigidbody2D rb)
    {
        print("move left");
        rb.velocity = new Vector2(-moveSpeed, rb.velocity.y);
        
        if (rb.transform.localScale.x > 0)
        {
            rb.transform.localScale = new Vector3(-Mathf.Abs(rb.transform.localScale.x), rb.transform.localScale.y, rb.transform.localScale.z);
        }
        if (rb == player1Rb)
        {
            animator1.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
        }
        else if (rb == player2Rb)
        {
            animator2.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
        }
       
    }

    void MoveRight(Rigidbody2D rb)
    {
        print("Move Right");
        rb.velocity = new Vector2(moveSpeed, rb.velocity.y);
        if (rb.transform.localScale.x < 0)
        {
            rb.transform.localScale = new Vector3(Mathf.Abs(rb.transform.localScale.x), rb.transform.localScale.y, rb.transform.localScale.z);
        }
        if (rb == player1Rb)
        {
            animator1.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
        }
        else if (rb == player2Rb)
        {
            animator2.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
        }
        
    }

    void Jump(Rigidbody2D rb)
    {
        if (Mathf.Abs(rb.velocity.y) < 0.001f)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            if (rb == player1Rb)
            {
                audioManager.PlaySound("Jump1");
            }
            else if (rb == player2Rb)
            {
                audioManager.PlaySound("Jump2");
            }
        }
        if (rb == player1Rb)
        {
            animator1.SetBool("IsJumping", true);
        }
        else if (rb == player2Rb)
        {
            animator2.SetBool("IsJumping", true);
        }
        
    }

    void Dash(Rigidbody2D rb, int direction, ref bool isDashing)
    {
        if (isDashing )
        {
              
               dashTime -= Time.deltaTime;
               rb.velocity = new Vector2(dashSpeed * direction, rb.velocity.y);
               if (dashTime <= 0f)
               {
                   isDashing = false;
               }
        }

     
      
        // Applique le dash dans la direction
                                                                        
                                                                                                                     
    }
}
