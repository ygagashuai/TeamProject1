using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Avx;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Runtime.CompilerServices;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public enum CM //What mode/powerup the player is currently in
    {
        Base = 0,
        Dog = 1,
        Bird = 2
    }

    private SpriteRenderer sprite;
    public Transform cam;
    public float level = 0f;
    private Rigidbody2D rb;
    [Header("Movement Settings")]
    public float dirx = 0f;
    private float leftDirection = -1f;
    private float rightDirection = 1f;
    public float speed = 0f;//speed for player
    private float snapMovementSpeed = 9f;
    public float knockbackForce = 8f;
    public bool knockedBack = false;
    public float jumpH = 5f;//jump high
    bool jump;
    public float DoubleJump = 2f;//double jump 
    public float DashDis = 15f;//dash distances
    public float CoolDownDash = 3f;// cool down for dash
    bool dashing = false;
    private bool IsRun;
    private bool IsJump;
    private Animator PlayerAnim;

    [Header("Health Settings")]
    [SerializeField] private Text HealthText;//show health
    public float Health = 5f;
    public Image HealthBar;
    private float MaxHealth, CurrentHealth;

    [SerializeField] private Text DashText;// show dash

    public float Dash = 0f;

    public float ShootAbility = 0f;//

    [SerializeField] private Text AbilityText;// show shoot ability

    public float ShootTime = 0f;//shoot time 
    public float StartCount = 0f;

    public GameObject BulletPrefab;// prefab for bullet

    public Transform FirePoint;// where bullet shoot
    [Header("Ability Settings")]
    public float DogTimer = 15f;
    public float DogTimerMax = 15f;
    public float BirdTimer = 10f;
    public float BirdTimerMax = 15f;
    public float currentYValue;
    public float BulletSpeed = 10f;//bullet speed

    
    public CM Mode = CM.Base;//Variable for the player's current mode.

    

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        jump = true;

        MaxHealth = 100f;
        CurrentHealth = MaxHealth;

        PlayerAnim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
        //all show the text on hud
        HealthText.text = "Health : " + MaxHealth;

        DashText.text = "Dash : " + Dash;

        AbilityText.text = "Shoot Ability :" + ShootAbility;

        Debug.Log(IsJump);

        Debug.Log(speed);

        if (Input.GetKey(KeyCode.RightArrow))
        {

            rb.linearVelocityX = 1f;
            speed += rb.linearVelocityX * snapMovementSpeed * Time.deltaTime;
            SpeedCheck(5f);
        }
        
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            rb.linearVelocityX = 1f;
            speed += rb.linearVelocityX * snapMovementSpeed * Time.deltaTime;
            SpeedCheck(5f);
        }

        if (dirx == 0){
            speed = speed -= 1f * Time.deltaTime;
            rb.linearVelocityX = speed;
        }

        if (Mode == CM.Base)//Checks if player is in no forms, then changes values accordingly
        {
            jumpH = 5f;
            rb.gravityScale = 1f;
            DashDis = 15f;
        }
        else if (Mode == CM.Dog)//Checks if player is in the Dog form, then changes values accordingly
        {
            speed = 12f;
            jumpH = 8f;
            DashDis = 40f;
        }
        else if (Mode == CM.Bird)//Checks if player is in Bird form, then changes values accordingly
        {
            if (Input.GetKeyDown(KeyCode.L))
            {
                currentYValue = rb.position.y; //Gets the current vertical position of the player
            }
            if (Input.GetKey(KeyCode.L))
            {
                rb.linearVelocityY = 0f; //locks the player's position until the button is let go
            }
        }
        // player movement in horizontral
        dirx = Input.GetAxisRaw("Horizontal");

        IsRun = dirx != 0f;// isrun = falsue when not moving , isrun = trun when moving
        PlayerAnim.SetBool("IsRun", IsRun);//play animation

        if (rb.linearVelocity.y > 0.3f)
        {

            IsJump = true;

        }
        else
        {
            IsJump = false;
        }
        

        if (!dashing && !knockedBack)//player move when not dash and knockbak
        {
            rb.linearVelocity = new Vector2(dirx * speed, rb.linearVelocity.y);
        }
        if (DogTimer >= 0f) //Timer until the dog form ends.
        {
            DogTimer -= Time.deltaTime;
            if (DogTimer < 0f && Mode == CM.Dog)//Ends dog form.
            {
                Mode = CM.Base;
                DogTimer = DogTimerMax;
            }
        }
        if (BirdTimer >= 0f)
        {
            BirdTimer -= Time.deltaTime;
            if(BirdTimer < 0f && Mode == CM.Bird)
            {
                Mode = CM.Base;
                BirdTimer = BirdTimerMax;
            }
        }

        if (dirx == -1){
            sprite.flipX = true;
        } else {
            sprite.flipX = false;
            sprite.flipX = false;
        }

        

        //jump and double jump
        if (Input.GetButtonDown("Jump") && jump == true && DoubleJump >= 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpH);
            DoubleJump -= 1;
            PlayerAnim.Play("PlayerJump");
            
            
            if (DoubleJump == 0)//after two jum, jump become false
            {
                jump = false;

             

            }

        }
        if (Input.GetKeyDown(KeyCode.G) && Mode == CM.Base) //Dog form testing button
        {
            SetMode(CM.Dog);

        }
        if (Input.GetKeyDown(KeyCode.B) && Mode == CM.Base) //Dog form testing button
        {
            SetMode(CM.Bird);

        }
        CoolDownDash += Time.deltaTime;
        if (CoolDownDash >= 3)//dash cool down
        {
            Dash = 1;
        }

        if (Input.GetKeyDown(KeyCode.K) && CoolDownDash >= 3)//press k to dash when cool down > 3
        {
            dashing = true;

            if (dirx >= 0)
            {
                rb.linearVelocity = new Vector2(DashDis, 0);//dash right when no moving or move to right
            }
            else if (dirx < 0)
            {
                rb.linearVelocity = new Vector2(-DashDis, 0);//dash left
            }

            CoolDownDash = 0;

            Dash = 0;

            Invoke("StopDash", 0.2f);
        }

        if (Input.GetKeyDown(KeyCode.J) && ShootAbility >= 1)// press j to shoot when player have shoot Ability 
        {

            Shoot();

            StartCount = 1f;

        }
        if (StartCount == 1)// start count , when player shoot after 5 second stop shooting 
        {
            ShootTime += Time.deltaTime;
            if (ShootTime >= 5)
            {
                StartCount = 0;

                ShootAbility -= 1f;

                ShootTime = 0;

            }
        }
        //load losescenes when the health equal 0
        if (MaxHealth == 0 | CurrentHealth == 0)
        {
            SceneManager.LoadScene("LoseScenes");
        }


    }
    void StopDash()//stop dash
    {
        dashing = false;
    }
    public void Knockback(float direction)// applies knockback to the player when hit
    {
        knockedBack = true;

        rb.linearVelocity = new Vector2(direction * knockbackForce, rb.linearVelocity.y);// applies horizontal velocity to push the player
        Invoke(nameof(EndKnockback), 0.2f);//end in 0.2 second
    }
    

    void EndKnockback()// no knockback
    {
        knockedBack = false;
    }
    void Shoot()// shooting 
    {
        GameObject bullet = Instantiate(BulletPrefab, FirePoint.position, FirePoint.rotation);// sapwen the bulletb in this position 

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        rb.linearVelocity = FirePoint.right * BulletSpeed;//move bullet

    }
    void ChangeHealth(float delat)//change the health
    {
        CurrentHealth = Mathf.Clamp(CurrentHealth + delat, 0, MaxHealth);

        HealthBar.fillAmount = CurrentHealth / MaxHealth;
    }

    void SpeedCheck(float speedMax)
    {
        if (speed >= speedMax)
        {
            speed = speedMax;
        }
    }
    public void SetMode(CM m)//Function to change the player's form.
    {
        Mode = m;
        if (m == CM.Dog)
        {
            DogTimer = DogTimerMax;
        }
        if(m == CM.Bird)
        {
            BirdTimer = BirdTimerMax;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground" && DoubleJump >= 0) //player only can jump after touch ground
        {

            jump = true;

            DoubleJump = 2;
        }
        //Decrease health when hit by the enemy
        if (collision.gameObject.CompareTag("Enemy"))
        {
            ContactPoint2D contact = collision.GetContact(0);


            if (contact.normal.y > 0.5f && rb.linearVelocity.y <= 0)
            {
                // Destroy the enemy
                Destroy(collision.gameObject);
            }
            else//if not kill the enemy then decrease health
            {
                ChangeHealth(-20);

                MaxHealth -= 20f;
            }

        }
        if (collision.gameObject.CompareTag("Ball"))//decrease the health when player hit by the enemy ball
        {
            ChangeHealth(-20);

            MaxHealth -= 20f;
        }
        //load end scenes when touch end point
        if (collision.gameObject.CompareTag("End Point"))
        {

            SceneManager.LoadScene("EndScenes");

        }
        // get shoot ability when touch shootability item and show on the hud
        if (collision.gameObject.CompareTag("ShootAbility"))
        {
            Destroy(collision.gameObject);

            ShootAbility += 1;

            AbilityText.text = "Shoot Ability :" + ShootAbility;

        }
        if (collision.gameObject.CompareTag("DogPickup"))
        {
            SetMode(CM.Dog);
        }
        if (collision.gameObject.CompareTag("BirdPickup"))
        {
            SetMode(CM.Bird);
        }


    }


}
