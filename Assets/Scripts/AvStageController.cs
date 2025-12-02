using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AvStageController : MonoBehaviour
{
    public IMDBTokenizer tokenizer;
    public SentimentModel modelRunner;
    public Button sendBtn;
    public Button returnBtn;
    public TextMeshProUGUI feedback1;
    public TextMeshProUGUI feedback2;
    public TMP_InputField inputText;
    public Image currentMovie;

    void Start()
    {
        feedback1.gameObject.SetActive(false);
        feedback2.gameObject.SetActive(false);
        sendBtn.onClick.AddListener(SendAV);
        returnBtn.onClick.AddListener(Return);
    }

    public void Return() {
        feedback1.text = "";
        feedback2.text = "";
        FindFirstObjectByType<MovieController>().ReturnMovieStage();
    }

    public void SetCurrentMovie(Sprite movie)
    {
        currentMovie.sprite = movie;
    }

    public void SendAV()
    {
        string text = inputText.text;

        int[] tokens = tokenizer.EncodeText(text);

        FindFirstObjectByType<HMMController>().SendAV(text);

        float LLMsentiment = modelRunner.Predict(tokens);

        inputText.text = "";

        if (LLMsentiment > 0.5f)
        {
            feedback1.color = Color.green;
            feedback1.text = $"POSITIVE - {LLMsentiment:F2}";
        }
        else if (LLMsentiment == 0.5)
        {
            feedback1.color = Color.white;
            feedback1.text = $"NEUTRAL - {LLMsentiment:F2}";
        }
        else
        {
            feedback1.color = Color.red;
            feedback1.text = $"NEGATIVE - {LLMsentiment:F2}";
        }
        feedback1.gameObject.SetActive(true);
    }

    public void SetFeedback2(string message)
    {
        feedback2.text = message;
        if (message == "Positivo")
        {
            feedback2.color = Color.green;
        }else if(message == "Negativo")
        {
            feedback2.color = Color.red;
        }
        else
        {
            feedback2.color = Color.white;
        }
       feedback2.gameObject.SetActive(true);
    }
}
