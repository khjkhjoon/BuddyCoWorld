using UnityEngine;

namespace Buddyco
{
	public class ThirdPersonCam : MonoBehaviour
	{
		// == 카메라 설정 관련 변수들 ==
		public Transform player;  // 카메라가 따라갈 플레이어의 Transform
		public Vector3 pivotOffset = new Vector3(0.0f, 1.7f, 0.0f); // 카메라 중심점
		public Vector3 camOffset = new Vector3(0.0f, 0.0f, -3.0f);  // 카메라 위치

		public float smooth = 10f;  // 카메라 움직임의 부드러움 정도 (Lerp 속도 조절)


		//== 카메라 회전 관련 변수들 ==
		public float horizontalAimingSpeed = 6f;  // 좌우 회전 속도
		public float verticalAimingSpeed = 6f;    // 상하 회전 속도
		public float maxVerticalAngle = 30f;      // 카메라 상하 회전 최대 각도
		public float minVerticalAngle = -60f;     // 카메라가 상하 회전 최소 각도

		// == 입력 키 설정 ==
		public string XAxis = "Analog X";
		public string YAxis = "Analog Y";

		//== 내부 변수들 ==
		private float angleH = 0;  // 카메라의 가로(좌우) 회전 각도
		private float angleV = 0;  // 카메라의 세로(상하) 회전 각도
		private Transform cam;     // 현재 카메라의 Transform

		//== 카메라 위치 보간용 변수들 ==
		private Vector3 smoothPivotOffset;  //현재 보간 중인 중심점 오프셋 값
		private Vector3 smoothCamOffset;    //현재 보간 중인 카메라 오프셋 값
		private Vector3 targetPivotOffset;  //목표 중심점 오프셋
		private Vector3 targetCamOffset;    //목표 카메라 오프셋

		//== 카메라 시야(FOV) 관련 변수들 ==
		private float defaultFOV;              //기본 시야각                             
		private float targetFOV;               //목표 시야각                       
		private float targetMaxVerticalAngle;  //현재 카메라가 올려다볼 수 있는 최대 각도                         

		private bool isCustomOffset; //카메라 오프셋 커스텀 여부

		public float GetH => angleH;

		void Awake()
		{
			cam = transform;

			//카메라 기본 위치 설정
			cam.position = player.position + Quaternion.identity * pivotOffset + Quaternion.identity * camOffset;
			cam.rotation = Quaternion.identity;

			//기본 값 초기화
			smoothPivotOffset = pivotOffset;
			smoothCamOffset = camOffset;
			defaultFOV = cam.GetComponent<Camera>().fieldOfView;  //기본 시야각 저장
			angleH = player.eulerAngles.y;  //플레이어의 회전값으로 카메라 초기 방향 설정

			ResetTargetOffsets();
			ResetFOV();
			ResetMaxVerticalAngle();

			//Y 오프셋이 0 이상이면 충돌 검사 시 무시됨 -> 경고 메시지 출력
			if (camOffset.y > 0)
				Debug.LogWarning("Vertical Cam Offset (Y) will be ignored during collisions!\n" +
					"It is recommended to set all vertical offset in Pivot Offset.");
		}

		void Update()
		{
			// 대화 중일 때는 카메라 회전 처리하지 않음
			if (PlayerController.instance != null && PlayerController.instance.isTalk)
			{
				// 카메라 위치만 업데이트 (회전은 고정)
				cam.position = player.position + Quaternion.Euler(0, angleH, 0) * smoothPivotOffset + 
							Quaternion.Euler(-angleV, angleH, 0) * smoothCamOffset;
				return;
			}
		
			//Mouse:
			angleH += Mathf.Clamp(Input.GetAxis("Mouse X"), -1, 1) * horizontalAimingSpeed;
			angleV += Mathf.Clamp(Input.GetAxis("Mouse Y"), -1, 1) * verticalAimingSpeed;
			//Joystick:
			angleH += Mathf.Clamp(Input.GetAxis(XAxis), -1, 1) * 60 * horizontalAimingSpeed * Time.deltaTime;
			angleV += Mathf.Clamp(Input.GetAxis(YAxis), -1, 1) * 60 * verticalAimingSpeed * Time.deltaTime;

			//상하 회전 각도 제한
			angleV = Mathf.Clamp(angleV, minVerticalAngle, targetMaxVerticalAngle);

			//카메라 회전 적용
			Quaternion camYRotation = Quaternion.Euler(0, angleH, 0);
			Quaternion aimRotation = Quaternion.Euler(-angleV, angleH, 0);
			cam.rotation = aimRotation;

			//FOV 변경
			cam.GetComponent<Camera>().fieldOfView = Mathf.Lerp(cam.GetComponent<Camera>().fieldOfView, targetFOV, Time.deltaTime);

			//충돌 감지 및 카메라 위치 조정
			Vector3 baseTempPosition = player.position + camYRotation * targetPivotOffset;
			Vector3 noCollisionOffset = targetCamOffset;
			while (noCollisionOffset.magnitude >= 0.2f)
			{
				if (DoubleViewingPosCheck(baseTempPosition + aimRotation * noCollisionOffset))
					break;
				noCollisionOffset -= noCollisionOffset.normalized * 0.2f;
			}
			if (noCollisionOffset.magnitude < 0.2f)
				noCollisionOffset = Vector3.zero;

			// No intermediate position for custom offsets, go to 1st person.
			bool customOffsetCollision = isCustomOffset && noCollisionOffset.sqrMagnitude < targetCamOffset.sqrMagnitude;

			//최종 카메라 위치 적용 (Lerp를 사용하여 부드러운 이동)
			smoothPivotOffset = Vector3.Lerp(smoothPivotOffset, customOffsetCollision ? pivotOffset : targetPivotOffset, smooth * Time.deltaTime);
			smoothCamOffset = Vector3.Lerp(smoothCamOffset, customOffsetCollision ? Vector3.zero : noCollisionOffset, smooth * Time.deltaTime);

			cam.position = player.position + camYRotation * smoothPivotOffset + aimRotation * smoothCamOffset;
		}

		//카메라 충돌 검사 (앞뒤에서 확인)
		public void SetTargetOffsets(Vector3 newPivotOffset, Vector3 newCamOffset)
		{
			targetPivotOffset = newPivotOffset;
			targetCamOffset = newCamOffset;
			isCustomOffset = true;
		}

		public void ResetTargetOffsets()
		{
			targetPivotOffset = pivotOffset;
			targetCamOffset = camOffset;
			isCustomOffset = false;
		}

		public void ResetYCamOffset()
		{
			targetCamOffset.y = camOffset.y;
		}

		public void SetYCamOffset(float y)
		{
			targetCamOffset.y = y;
		}

		public void SetXCamOffset(float x)
		{
			targetCamOffset.x = x;
		}

		//커스텀 시야각 적용
		public void SetFOV(float customFOV)
		{
			this.targetFOV = customFOV;
		}

		public void ResetFOV()
		{
			this.targetFOV = defaultFOV;
		}

		public void SetMaxVerticalAngle(float angle)
		{
			this.targetMaxVerticalAngle = angle;
		}

		public void ResetMaxVerticalAngle()
		{
			this.targetMaxVerticalAngle = maxVerticalAngle;
		}

		//카메라 충돌 감지 체크 (카메라와 플레이어 사이 장애물 확인)
		bool DoubleViewingPosCheck(Vector3 checkPos)
		{
			return ViewingPosCheck(checkPos) && ReverseViewingPosCheck(checkPos);
		}

		//카메라에서 플레이어 방향으로 장애물 여부 확인
		bool ViewingPosCheck(Vector3 checkPos)
		{
			Vector3 target = player.position + pivotOffset;
			Vector3 direction = target - checkPos;
			//카메라에서 플레이어 방향으로 레이 발사
			if (Physics.SphereCast(checkPos, 0.2f, direction, out RaycastHit hit, direction.magnitude))
			{
				if (hit.transform != player && !hit.transform.GetComponent<Collider>().isTrigger)
				{
					return false;
				}
			}
			return true;
		}

		//플레이어에서 카메라 방향으로 장애물 여부 확인
		bool ReverseViewingPosCheck(Vector3 checkPos)
		{
			Vector3 origin = player.position + pivotOffset;
			Vector3 direction = checkPos - origin;
			if (Physics.SphereCast(origin, 0.2f, direction, out RaycastHit hit, direction.magnitude))
			{
				if (hit.transform != player && hit.transform != transform && !hit.transform.GetComponent<Collider>().isTrigger)
				{
					return false;
				}
			}
			return true;
		}

		// Get camera magnitude.
		public float GetCurrentPivotMagnitude(Vector3 finalPivotOffset)
		{
			return Mathf.Abs((finalPivotOffset - smoothPivotOffset).magnitude);
		}

		public void FocusOnTarget(Transform target)
		{
			Vector3 newPivotOffset = target.position - player.position;  // NPC 위치 중심으로 변경
			Vector3 newCamOffset = new Vector3(0, 2, -2); // 적절한 거리 설정 (조정 가능)

			SetTargetOffsets(newPivotOffset, newCamOffset);
		}

		public void ResetCamera()
		{
			ResetTargetOffsets(); // 기존 위치로 복귀
		}
	}
}