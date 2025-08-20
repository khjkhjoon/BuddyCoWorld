using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System;


namespace Buddyco
{
    //Unity 속성(Attribute)으로 사용되도록 정의
    //필드에만 적용 가능
    //같은 필드에 여러 번 적용할 수 없음 (AllowMultiple = false)
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class EnforceTypeAttribute : PropertyAttribute
    {
        public Type RequiredType { get; } //이 속성을 붙인 필드가 가져야 하는 타입을 저장하는 변수

        //생성자에서 제한할 타입을 받아서 RequiredType 변수에 저장
        public EnforceTypeAttribute(Type requiredType)
        {
            RequiredType = requiredType;
        }
    }

    //Unity의 Inspector에서 EnforceTypeAttribute 속성을 가진 필드를 원하는 방식으로 표시하도록 설정하는 클래스
    //Unity 에디터에서 필드의 값을 강제할 수 있도록 커스텀 드로어를 만듦.
    [CustomPropertyDrawer(typeof(EnforceTypeAttribute))]
    public class EnforceTypeDrawer : PropertyDrawer
    {
        //position → 필드가 그려질 위치
        //property → 현재 필드(속성을 적용한 필드)
        //label → 필드의 이름
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            //현재 필드의 속성(EnforceTypeAttribute)을 가져옴.
            EnforceTypeAttribute enforceType = (EnforceTypeAttribute)attribute;

            //속성이 적용된 필드가 오브젝트 참조(GameObject, MonoBehaviour 등)인지 확인.
            if (property.propertyType == SerializedPropertyType.ObjectReference)
            {
                //에디터에서 ObjectField를 그릴 때, enforceType.RequiredType만 선택 가능하도록 함
                EditorGUI.BeginProperty(position, label, property);
                property.objectReferenceValue = EditorGUI.ObjectField(position, label, property.objectReferenceValue, enforceType.RequiredType, true);
                EditorGUI.EndProperty();
            }
            //속성이 리스트(List<>)인데, Object 타입이 아니면 경고 메시지를 표시함.
            else if (property.isArray && property.propertyType == SerializedPropertyType.Generic)
            {
                EditorGUI.LabelField(position, label.text, "Use this attribute only with List<Object> or Object fields.");
            }
            //만약 객체 참조 필드가 아니라면, 속성을 잘못 사용했다고 메시지를 띄움.
            else
            {
                EditorGUI.LabelField(position, label.text, "This attribute can only be used with object references.");
            }
        }
    }
}