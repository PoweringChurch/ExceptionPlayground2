using UnityEngine;

public class BallMovement : MonoBehaviour 
{
	private Teleporter porter;

	// Use this for initialization
	void Start () 
	{
		porter = new Teleporter (Camera.main);
	}
	
	// Update is called once per frame
	void Update () 
	{
		porter.Wrap (gameObject);	
	}
}
