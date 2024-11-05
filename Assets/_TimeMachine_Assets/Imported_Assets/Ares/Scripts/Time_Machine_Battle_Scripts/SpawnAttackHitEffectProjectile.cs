using System.Collections.Generic;
using UnityEngine;

public class SpawnAttackHitEffectProjectile : MonoBehaviour {

	[HideInInspector] public bool useTarget;
	[HideInInspector] public bool use2D;
	[HideInInspector] public bool cameraShake;

	public RectTransform backgroundTransform;

	// Shake duration, intensity, and damping
	public float shakeDuration = 0.3f;
	public float shakeIntensity = 1.0f;
	public float dampingSpeed = 1.5f;

	// Original position of the background
	private Vector3 originalPosition;
	//	public Text effectName;
	[HideInInspector] public BattleRotateToMouseScript rotateToMouse;
	[HideInInspector] public GameObject firePoint;
	public GameObject cameras;
	[HideInInspector] public GameObject target;
	[HideInInspector] public Ares.Actor targetActor;
    public List<GameObject> VFXs = new List<GameObject> ();

	private int count = 0;
	private float timeToFire = 0f;
	[HideInInspector] public GameObject effectToSpawn;
	[HideInInspector] public List<Camera> camerasList = new List<Camera> ();
	[HideInInspector] public Camera singleCamera;
	[HideInInspector] public Ares.Examples.ThrowAttack throwAttack;
	[HideInInspector] public ConsumableItemEffectManager consumableItemEffectManager;

	[HideInInspector] public static SpawnAttackHitEffectProjectile Instance;

	public GameObject defaultAttack;
	
 
	// Private variables to manage the shake effect
	private float currentShakeDuration = 0f;


	[SerializeField] private AudioClip[] attackSounds;
	[SerializeField] private AudioClip[] takeHitSounds;
	[SerializeField] private AudioSource audioSource;

	private void OnHitTarget()
	{
		currentShakeDuration = shakeDuration;
 
        targetActor.actorComponentHolder.characterMaterial.color = Color.red;

		audioSource.PlayOneShot(takeHitSounds[Random.Range(0,takeHitSounds.Length)]);
		Invoke(nameof(ResetHitTarget),0.5f);

	}
	private void ResetHitTarget()
    {
		targetActor.actorComponentHolder.characterMaterial.color = Color.white;
	}


	private void Awake()
    {
        Instance = this;
    }
    void Start ()
	{
		originalPosition = backgroundTransform.anchoredPosition;


		if (cameras.transform.childCount > 0) {
			for (int i = 0; i < cameras.transform.childCount; i++) {
				camerasList.Add (cameras.transform.GetChild (i).gameObject.GetComponent<Camera> ());
			}
			if(camerasList.Count == 0){
				Debug.Log ("Please assign one or more Cameras in inspector");
			}
		} else {
			singleCamera = cameras.GetComponent<Camera> ();
			if (singleCamera != null)
				camerasList.Add (singleCamera);
			else
				Debug.Log ("Please assign one or more Cameras in inspector");
		}

		if(VFXs.Count>0)
			effectToSpawn = VFXs[0];
		else
			Debug.Log ("Please assign one or more VFXs in inspector");
		
		//if (effectName != null) effectName.text = effectToSpawn.name;

		if (camerasList.Count > 0) {
			/*rotateToMouse.SetCamera (camerasList [camerasList.Count - 1]);
			if(use2D)
				rotateToMouse.Set2D (true);
			rotateToMouse.StartUpdateRay ();*/
		}
		else
			Debug.Log ("Please assign one or more Cameras in inspector");

        if (useTarget && target != null)
        {
            var collider = target.GetComponent<BoxCollider>();
            if (!collider)
            {
                target.AddComponent<BoxCollider>();
            }
        }
    }

	void Update () {
		/*if (Input.GetKey (KeyCode.Space) && Time.time >= timeToFire || Input.GetMouseButton (0) && Time.time >= timeToFire) {
			timeToFire = Time.time + 1f / effectToSpawn.GetComponent<ProjectileMoveScript>().fireRate;
			SpawnVFX ();	
		}*/

		if (Input.GetKeyDown (KeyCode.D))
			Next ();
		if (Input.GetKeyDown (KeyCode.A)) 
			Previous ();	
		if (Input.GetKeyDown (KeyCode.C))
			SwitchCamera ();	
		if (Input.GetKeyDown (KeyCode.Alpha1))
			CameraShake ();
		if (Input.GetKeyDown (KeyCode.X))
			ZoomIn ();
		if (Input.GetKeyDown (KeyCode.Z))
			ZoomOut ();

		if (currentShakeDuration > 0)
		{
			// Apply random shake offset
			Vector2 shakeOffset = Random.insideUnitCircle * shakeIntensity;
			backgroundTransform.anchoredPosition = originalPosition + new Vector3(shakeOffset.x, shakeOffset.y, 0);

			// Decrease shake duration
			currentShakeDuration -= Time.deltaTime * dampingSpeed;
		}
		else
		{
			// Reset shake duration and position when done
			currentShakeDuration = 0f;
			backgroundTransform.anchoredPosition = originalPosition;
		}
	}

	public void SpawnVFX () {
		GameObject vfx; 
		 
		if (firePoint != null) {

			if (effectToSpawn == null)
			{
				vfx = Instantiate(defaultAttack, firePoint.transform.position, Quaternion.identity);
				print("Using default Attack Fx");
			}
			else
			{
				if (consumableItemEffectManager)
				{
					var position = Camera.main.transform.position;
					vfx = Instantiate(effectToSpawn, position, Quaternion.identity);

				}
				else
				{
					vfx = Instantiate(effectToSpawn, firePoint.transform.position, Quaternion.identity);
				}
			}
			if (!useTarget)
            {
              /* if (rotateToMouse != null)
                {
                    vfx.transform.localRotation = rotateToMouse.GetRotation();
                }
                else Debug.Log("No RotateToMouseScript found on firePoint.");*/
            }
            else
            {
                if (target != null)
                {
					var projectileMoveScript = vfx.GetComponent<ProjectileMoveScript>();
					audioSource.PlayOneShot(attackSounds[Random.Range(0, attackSounds.Length)]);

					projectileMoveScript.SetTarget(targetActor,target, OnHitTarget);
					projectileMoveScript.throwAttack1 = throwAttack;
					projectileMoveScript.consumableItemEffectManager = consumableItemEffectManager;


					consumableItemEffectManager = null;
					throwAttack = null;
					// rotateToMouse.RotateToMouse(vfx, target.transform.position);
					RotateToMouse(vfx, target.transform.position);
                }
                else
                {
                    Destroy(vfx);
                    Debug.Log("No target assigned.");
                }
            }
		}
		else
			vfx = Instantiate (effectToSpawn);		
	}
    public void RotateToMouse(GameObject obj, Vector3 destination)
    {
      var  direction = destination - obj.transform.position;
      var  rotation = Quaternion.LookRotation(direction);
        obj.transform.localRotation = Quaternion.Lerp(obj.transform.rotation, rotation, 1);
    }
    public void Next () {
		count++;

		if (count > VFXs.Count)
			count = 0;

		for(int i = 0; i < VFXs.Count; i++){
			if (count == i)	effectToSpawn = VFXs [i];
			//if (effectName != null)	effectName.text = effectToSpawn.name;
		}
	}

	public void Previous () {
		count--;

		if (count < 0)
			count = VFXs.Count;

		for (int i = 0; i < VFXs.Count; i++) {
			if (count == i) effectToSpawn = VFXs [i];
			//if (effectName != null)	effectName.text = effectToSpawn.name;
		}
	}

	public void CameraShake () {
		cameraShake = !cameraShake;
	}

	public void ZoomIn () {
		if (camerasList.Count > 0) {
			if (!camerasList [0].orthographic) {
				if (camerasList [0].fieldOfView < 101) {
					for (int i = 0; i < camerasList.Count; i++) {
						camerasList [i].fieldOfView += 5;
					}
				}
			} else {
				if (camerasList [0].orthographicSize < 10) {
					for (int i = 0; i < camerasList.Count; i++) {
						camerasList [i].orthographicSize += 0.5f;
					}
				}
			}
		}
	}

	public void ZoomOut () {
		if (camerasList.Count > 0) {
			if (!camerasList [0].orthographic) {
				if (camerasList [0].fieldOfView > 20) {
					for (int i = 0; i < camerasList.Count; i++) {
						camerasList [i].fieldOfView -= 5;
					}
				}
			} else {
				if (camerasList [0].orthographicSize > 4) {
					for (int i = 0; i < camerasList.Count; i++) {
						camerasList [i].orthographicSize -= 0.5f;
					}
				}
			}
		}
	}

	public void SwitchCamera () {
		if (camerasList.Count > 0) {
			for (int i = 0; i < camerasList.Count; i++) {
				if (camerasList [i].gameObject.activeSelf) {
					camerasList [i].gameObject.SetActive (false);
					if ((i + 1) == camerasList.Count) {
						camerasList [0].gameObject.SetActive (true);
						rotateToMouse.SetCamera (camerasList [0]);
						break;
					} else {
						camerasList [i + 1].gameObject.SetActive (true);
						rotateToMouse.SetCamera (camerasList [i + 1]);
						break;
					}
				}
			}
		}
	}
}
