using UnityEngine;

public class BallScript : MonoBehaviour 
{

	public GameObject ballPrefab;


	void Start () 
	{

		GameObject ball = (GameObject)Instantiate (ballPrefab, new Vector3(-3.0F,4.0F,0),Quaternion.identity); 
		ball.name = "Ball 1";
	}
	
	// Update is called once per frame
	void Update () 
	{
		
	}
}
