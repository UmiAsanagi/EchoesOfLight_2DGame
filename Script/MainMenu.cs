using System.Collections; 
using System.Collections.Generic; 
using UnityEngine; 
using UnityEngine.SceneManagement; 
 
public class MainMenu : MonoBehaviour 
{ 
    void Start() 
    { 
         
    } 
    void Update() 
    { 
         
    } 
    public void StartLevel() 
    { 
        SceneManager.LoadScene("SampleScene"); 
    } 
    public void StartLevelAgain() 
    { 
        SceneManager.LoadScene("MainMenu"); 
    } 
    public void QuitGame() 
    { 
        Application.Quit(); 
        Debug.Log("Game is Exiting"); 
    } 
}