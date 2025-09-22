 using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

[System.Serializable]
public class Thrd_Boundary 
{
	public float xMin, xMax, zMin, zMax;
}

public class playerConroller : MonoBehaviour 
{

	public Thrd_Boundary boundary;

	public float speed;
	public float tilt;

	public GameObject shot;
	public Transform shotSpawn;
	public float FireRate;
	private float nextFire;
	int count3;

	public Vector3 movement;
	float time_m;
	private float smoothInputVertical;
	public float sensitivity = 5;
	public float gravity = 3;
	RaycastHit hit;
	Ray ray;

	float previous; 
	float velocity;

	private Vector3 screenPoint;
	private Vector3 offset;

	private bool isSensor;

	void Start()
	{
		DesiderSensor ();
	}
	void DesiderSensor()
	{
		//	print ("Input is Sensor : " + PlayerPrefs.GetInt(PPs.PPINPUT_TOGGLE));		
		//0 sensor
		//1 touch
		if (PlayerPrefs.GetInt (PPs.PPINPUT_TOGGLE) == 0) {
			isSensor = true;
		} else {
			isSensor = false;
		}
	}
	public void Update()
	{
		if(!isSensor)
			MyTouch_();
		//if (Input.GetButton ("Fire1") && Time.time > nextFire)
		if (Time.time > nextFire)
		{
			nextFire = Time.time + FireRate;
			Instantiate(shot,shotSpawn.position,shotSpawn.rotation);
			GetComponent<AudioSource>().Play();
		}
	
	}
	void OnMouseDown()
	{
	//		screenPoint = Camera.main.WorldToScreenPoint (gameObject.transform.position);
	//		offset = gameObject.transform.position - Camera.main.ScreenToWorldPoint (new Vector3 (Input.mousePosition.x, Input.mousePosition.y, screenPoint.z));
	}
	void OnMouseDrag()
	{
		/*
			Vector3 curScreenPoint = new Vector3 (Input.mousePosition.x, Input.mousePosition.y, screenPoint.z);		
			Vector3 curPosition = Camera.main.ScreenToWorldPoint (curScreenPoint);
			if (!isSensor) 
			{
				transform.position = curPosition;
			}
		*/
	}

	void MyTouch_() // need to keep player ahead of shuttle.
	{
		if(Input.touchCount > 0) 
		{
			// The screen has been touched so store the touch
			Touch touch = Input.GetTouch(0);
			if (touch.phase == TouchPhase.Stationary || touch.phase == TouchPhase.Moved) 
			{
				Plane plane = new Plane(Vector3.up, transform.position);
				Ray ray = Camera.main.ScreenPointToRay (Input.mousePosition);
				float dist;
			//	float deltaTouch = (touch.position.x - previousTouch.position.x);
				if (plane.Raycast (ray, out dist)) 
				{
					transform.position = Vector3.MoveTowards(transform.position, ray.GetPoint(dist), Time.deltaTime * 7);				
				}
			}
		}
	}

	
	void FixedUpdate()
	{
		GetComponent<Rigidbody> ().velocity = movement * speed;
		if (isSensor) 
		{
			float spd = Time.deltaTime * 25;
			transform.Translate(Input.acceleration.x * spd, 0, Input.acceleration.y * spd);
			//print ("ALL : " + Mathf.Clamp (Input.acceleration.y * spd, boundary.zMin, boundary.zMax));
			//print("Min : " + boundary.zMin + " MAx : "+ boundary.zMax + "Acc : " + Input.acceleration.y);


			GetComponent<Rigidbody> ().position = new Vector3
			(
					Mathf.Clamp (GetComponent<Rigidbody> ().position.x, boundary.xMin-1, boundary.xMax+1),
					0.0f,
					Mathf.Clamp (GetComponent<Rigidbody> ().position.z, boundary.zMin, boundary.zMax)
			);

		}
	//	velocity = (transform.position.x - previous) / Time.deltaTime; 
	//	transform.rotation = Quaternion.Euler(0f, 0.0f,velocity * 5);
	//	previous = transform.position.x; 				
	}
	public void OnTriggerEnter(Collider other)
	{
		if (other.tag == "EnemyBullet" || other.tag == "Enemy" || other.tag == "haz1" || other.tag == "haz2") 
		{
			lifeUpdate.life -- ;
		}
		if (count3 >= 4) 
		{
			Destroy (gameObject);
		}
	}
}
