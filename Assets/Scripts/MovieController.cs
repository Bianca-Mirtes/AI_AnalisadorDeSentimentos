using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class MovieController : MonoBehaviour
{
    public Sprite[] movies;
    public GameObject moviePrefab;
    public Transform content;

    public GameObject moviesStage;
    public GameObject avStage;
    public Button exitBtn;
    // Start is called before the first frame update
    void Start()
    {
        foreach (var movie in movies)
        {
            GameObject obj = Instantiate(moviePrefab, content);
            obj.GetComponent<Image>().sprite = movie;
            obj.GetComponent<Button>().onClick.AddListener(() => StartAv(movie));
        }
        exitBtn.onClick.AddListener(ExitGame);
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public void StartAv(Sprite movie){
        moviesStage.SetActive(false);
        avStage.SetActive(true);
        FindFirstObjectByType<AvStageController>().SetCurrentMovie(movie);
    }

    public void ReturnMovieStage(){
        moviesStage.SetActive(true);
        avStage.SetActive(false);
    }
}
