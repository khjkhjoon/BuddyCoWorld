using UnityEngine;

[CreateAssetMenu(fileName = "UnitData", menuName = "Game/Unit")]
public class UnitData : ScriptableObject
{
    public string unitName;          // 유닛 이름
    public int unitPropensity;       // 명성(성향) 선+, 악-
    public string unitPersona;       // >성격
    public string unitKind;          // 종족(씬에 따라)
    public GameObject unitModel;     // >오브젝트
    public Sprite unitImage;         // >이미지
    public string unitLocation;      // >위치
    public Transform unitCoordinate; // >리스폰 좌표
    public float moveSpeed;          // >이동 속도
    public int maxHealth;            // >최대 체력
    public int Damage;               // >공격력
    public float attackCooltime;     // >공격 쿨타임
}