using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    public GameObject borders;
    float elapsedTime = 0f;
    int score = 0;
    public float scoreMultiplier = 10f;
    public float thrustForce = 1f;
    public float maxSpeed = 5f;
    Rigidbody2D rb;
    public GameObject boosterFlame;
    public UIDocument uidocument;
    Label scoreText;
    public GameObject explotionEffect;
    Button restartButton;
    Label Highestscore;
    int HighestScorePrefs;
    [SerializeField] private AudioSource explosionsound;
    public AudioSource Thruster;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //find ScoreLabel from UI
        scoreText = uidocument.rootVisualElement.Q<Label>("ScoreLabel");

        //fing RestartButton from UI then make it None then if clicked use ReloadScene
        restartButton = uidocument.rootVisualElement.Q<Button>("RestartButton");
        restartButton.style.display = DisplayStyle.None;
        restartButton.clicked += ReloadScene;

        //Highest Score
        Highestscore = uidocument.rootVisualElement.Q<Label>("HighestScore");
        HighestScorePrefs = PlayerPrefs.GetInt("HighScore", 0);
        Highestscore.text = "Highest: " + HighestScorePrefs;

    }

    // Update is called once per frame
    void Update()
    {
        UpdateScore();

        MovePlayer();

        HHighestscore();


    }
    void UpdateScore()
    {
        scoreText.text = "score: " + score;
        elapsedTime += Time.deltaTime;
        score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
    }

    void HHighestscore()
    {
        if (HighestScorePrefs < score)
        {
            HighestScorePrefs = score;
            PlayerPrefs.SetInt("HighScore", HighestScorePrefs);
            PlayerPrefs.Save();
        }
        Highestscore.text = "Highest: " + HighestScorePrefs ;
    }

    void MovePlayer()
    {
        //Thruster sound play
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Thruster.Play();
        }
        else if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            Thruster.Stop();
        }

        //Move player
            if (Mouse.current.leftButton.isPressed)
        {
            //find mouse direction
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);

            //rotate rocket
            Vector2 direction = (mousePos - transform.position).normalized;
            transform.up = direction;

            //move rocket
            rb = GetComponent<Rigidbody2D>();
            rb.AddForce(direction * thrustForce);

            if (rb.linearVelocity.magnitude >= maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }

            boosterFlame.SetActive(true);


        }
        else
        {
            boosterFlame.SetActive(false);
        }
    }

    //destroy rocket
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
        Instantiate(explotionEffect, transform.position, transform.rotation);
        restartButton.style.display = DisplayStyle.Flex;
        Destroy(borders);
        explosionsound.Play();
        Thruster.Stop();
    }
    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
