using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Movement
{
    /// <summary>
    /// player camera movement script + zoom in out. Handles controls, mouse wheel, etc.
    /// </summary>
    public class CameraMovement : MonoBehaviour
    {
        public float scrollSpeed = 0.3f;

        public float edgeScrollSpeed = 10f;
        public int followSpeed = 2;

        public float minZoom = 4;
        public float maxZoom = 25;

        public float initialZoom = 8;
        public float initialCameraZ = -20;
        public float cameraZPerZoomUnit = 0.25f;

		public GameObject objectToFollow;

        private bool freeView;

        public void Awake()
        {
            Camera.main.orthographicSize = initialZoom;
			Camera.main.gameObject.transform.position = new Vector3(Camera.main.gameObject.transform.position.x, Camera.main.gameObject.transform.position.y, initialCameraZ);
		}

        public void Update()
        {
            if (freeView && (Input.GetMouseButton(0) || Input.GetMouseButton(1)))
			{
				freeView = false;
			}

            if (Gamesystem.Instance.MouseOverUi())
            {
                return;
            }

            // prostredni tlacitko stisknuty
			if (Input.GetMouseButton(2))
			{
				freeView = true;

		        float mouseX = Input.GetAxis("Mouse X");
		        float mouseY = Input.GetAxis("Mouse Y");

		        Vector3 cameraPos = new Vector3(-mouseX, -mouseY, 0);

		        float zoomBoost = Mathf.Max(1f, Camera.main.orthographicSize/10);

				transform.position += cameraPos * scrollSpeed * zoomBoost;
	        }
	        else
	        {
		        if (Input.GetAxis("Mouse ScrollWheel") > 0)
		        {
                    if (Camera.main.orthographicSize >= minZoom)
                    {
                        Camera.main.orthographicSize -= 1;
                        Camera.main.gameObject.transform.position = new Vector3(Camera.main.gameObject.transform.position.x, Camera.main.gameObject.transform.position.y, Camera.main.gameObject.transform.position.z + cameraZPerZoomUnit);
					}
		        }
				if (Input.GetAxis("Mouse ScrollWheel") < 0)
				{
                    if (Camera.main.orthographicSize <= maxZoom)
                    {
                        Camera.main.orthographicSize += 1;
                        Camera.main.gameObject.transform.position = new Vector3(Camera.main.gameObject.transform.position.x, Camera.main.gameObject.transform.position.y, Camera.main.gameObject.transform.position.z - cameraZPerZoomUnit);
					}
				}

				if (objectToFollow != null && !freeView)
				{
					Vector3 pos = objectToFollow.transform.position;
					pos.z = -10;

					transform.position = Vector3.Lerp(transform.position, pos, followSpeed * Time.deltaTime);
				}

				// Do camera movement by mouse position
		        if (Input.GetKey(KeyCode.LeftArrow))
		        {
			        transform.Translate(Vector3.right*-edgeScrollSpeed*Time.deltaTime);
		        }
		        if (Input.GetKey(KeyCode.RightArrow))
		        {
			        transform.Translate(Vector3.right * edgeScrollSpeed * Time.deltaTime);
		        }
		        if (Input.GetKey(KeyCode.DownArrow))
		        {
			        transform.Translate(Vector3.up * -edgeScrollSpeed * Time.deltaTime);
		        }
		        if (Input.GetKey(KeyCode.UpArrow))
		        {
					transform.Translate(Vector3.up * edgeScrollSpeed * Time.deltaTime);
		        }
	        }
        }
    }
}
