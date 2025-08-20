using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

namespace Buddyco
{
    public class SceneLoader : MonoBehaviour
    {
        protected static SceneLoader instance;
        public static SceneLoader Instance
        {
            get
            {
                if(instance == null)
                {
                    var obj = FindFirstObjectByType<SceneLoader>();
                    if(obj != null)
                    {
                        instance = obj;
                    }
                    else
                    {
                        instance = Create();
                    }
                }
                return instance;
            }

            private set
            {
                instance = value;
            }
        }

        [SerializeField]
        private CanvasGroup sceneLoaderCanvasGroup;
        [SerializeField]
        private Image progressBar;

        private string loadSceneName;

        [SerializeField]
        private LoadingText loadingText;

        private GameObject mapTitlePanel;
        private CanvasGroup mapTitleCanvasGroup;
        private TMP_Text mapTitleText;

        private System.Action _onSceneLoadedCallback;

        public static SceneLoader Create()
        {
            var SceneLoaderPrefab = Resources.Load<SceneLoader>("LoadingUI");
            return Instantiate(SceneLoaderPrefab);
        }

        private void Awake()
        {
            if (Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            mapTitlePanel = UIManager.instance.mapTitlePanel;
            mapTitleCanvasGroup = UIManager.instance.mapTitleCanvasGroup;
            mapTitleText = UIManager.instance.mapTitleText;
        }

        public void LoadScene(string sceneName, System.Action onSceneLoaded = null)
        {
            gameObject.SetActive(true);
            SceneManager.sceneLoaded += LoadSceneEnd;
            loadSceneName = sceneName;
            _onSceneLoadedCallback = onSceneLoaded;

            // 씬 로딩을 시작할 때마다 팁을 랜덤으로 변경
            loadingText.ShowRandomTip();

            StartCoroutine(Load(sceneName));
        }

        private IEnumerator Load(string sceneName)
        {
            progressBar.fillAmount = 0f;
            yield return StartCoroutine(Fade(true));

            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            op.allowSceneActivation = false;

            float timer = 0.0f;
            while (!op.isDone)
            {
                yield return null;
                timer += Time.unscaledDeltaTime;

                if (op.progress < 0.9f)
                {
                    progressBar.fillAmount = Mathf.Lerp(progressBar.fillAmount, op.progress, timer);
                    if (progressBar.fillAmount >= op.progress)
                    {
                        timer = 0f;
                    }
                }
                else
                {
                    progressBar.fillAmount = Mathf.Lerp(progressBar.fillAmount, 1f, timer);

                    if (progressBar.fillAmount == 1.0f)
                    {
                        op.allowSceneActivation = true;
                        yield break;
                    }
                }
            }
        }

        private void LoadSceneEnd(Scene scene, LoadSceneMode loadSceneMode)
        {
            if(scene.name == loadSceneName)
            {
                mapTitlePanel.SetActive(true);
                mapTitleCanvasGroup.alpha = 1f;
                mapTitleText.text = MapManager.instance.mapTitleText.text;

                StartCoroutine(Fade(false));

                _onSceneLoadedCallback?.Invoke();
                _onSceneLoadedCallback = null;

                SceneManager.sceneLoaded -= LoadSceneEnd;
            }
        }

        private IEnumerator Fade(bool isFadeIn)
        {
            float timer = 0f;

            while(timer <= 1f)
            {
                yield return null;
                timer += Time.unscaledDeltaTime * 0.5f;
                sceneLoaderCanvasGroup.alpha = Mathf.Lerp(isFadeIn ? 0 : 1, isFadeIn ? 1 : 0, timer);
            }

            if(!isFadeIn)
            {
                gameObject.SetActive(false);
            }
        }
    }
}