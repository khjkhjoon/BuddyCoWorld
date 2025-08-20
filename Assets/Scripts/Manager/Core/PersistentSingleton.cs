using UnityEngine;

namespace DesignPatterns.Singleton
{
    /// <summary>
    /// 싱글톤 디자인 패턴의 제네릭 및 영구적인 구현입니다. 씬 로딩/언로딩 간에도
    /// 유지되어야 하는 싱글톤에 이 클래스를 사용하세요.
    /// </summary>
    /// <typeparam name="T">싱글톤이 되어야 하는 MonoBehaviour의 타입.</typeparam>
    public class PersistentSingleton<T> : MonoBehaviour where T : Component
    {
        private static T s_Instance;

        public static T Instance
        {
            get
            {
                // 싱글톤 인스턴스가 존재하지 않는 경우, 씬에서 찾아봅니다
                if (s_Instance == null)
                {
                    s_Instance = FindFirstObjectByType<T>();

                    // 존재하지 않는 경우 Type T를 가진 새 GameObject를 생성합니다
                    if (s_Instance == null)
                    {
                        GameObject singletonObject = new();
                        s_Instance = singletonObject.AddComponent<T>();

                        // 싱글톤 인스턴스의 이름을 해당 타입으로 지정합니다
                        singletonObject.name = typeof(T).ToString();

                        DontDestroyOnLoad(singletonObject);
                    }
                }
                return s_Instance;
            }
        }

        protected virtual void Awake()
        {
            if (s_Instance == null)
            {
                s_Instance = this as T;
                DontDestroyOnLoad(this.gameObject);
            }
            else if (s_Instance != this)
            {
                Destroy(gameObject);
            }
        }
    }
}