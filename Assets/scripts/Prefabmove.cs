using UnityEngine;
using System.Collections;

public class Prefabmove : MonoBehaviour {
	private float speed = 4f;
	private Vector3 target;

	void Start () {
		target = new Vector3 (transform.position.x, 5.34f, transform.position.y);
		StartCoroutine (DestroyTimeObj());

	}
	

	void Update () {
		transform.position = Vector3.MoveTowards (transform.position, target, Time.deltaTime * speed); 
	}

	IEnumerator DestroyTimeObj() {
		while (true) {
			yield return new WaitForSeconds (5);
			Destroy (this.gameObject);
		}
	}
}
