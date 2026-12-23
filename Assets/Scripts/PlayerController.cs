using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRigid;
    private Animator  playerAnimation;
    public InputAction jumpAction;
    public ParticleSystem expPartical;
    public ParticleSystem dirtPartical;
    public AudioClip jumpSound;
    public AudioClip crashSound;
    public AudioSource playerSound;
    public float manForce = 10f;
    public float gravityModifire;
    public bool isPlayerOnGround = true;
    public bool gameOver;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRigid = GetComponent<Rigidbody>();
        playerAnimation = GetComponent<Animator>();
        playerSound = GetComponent<AudioSource>();
        jumpAction.Enable();

        Physics.gravity *= gravityModifire;


    }

    // Update is called once per frame
    void Update()
    {
        if (jumpAction.triggered && isPlayerOnGround && !gameOver)
        {
            playerRigid.AddForce(Vector3.up * manForce, ForceMode.Impulse);

            isPlayerOnGround = false;
            playerAnimation.SetTrigger("Jump_trig");
            dirtPartical.Stop();
            playerSound.PlayOneShot(jumpSound , 1.0f);
            
            
        }
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        
        if (collision.gameObject.CompareTag("Ground"))
        {
            dirtPartical.Play();
            isPlayerOnGround = true;
        }
        else if (collision.gameObject.CompareTag("Obstical"))
        {
            Debug.Log("GameFhinished");
            gameOver = true;
            playerAnimation.SetBool("Death_b", true);
            playerAnimation.SetInteger("DeathType_int", 1);
            dirtPartical.Stop();
            expPartical.Play();
          
            playerSound.PlayOneShot(crashSound , 1.0f);


        }
    }
}
