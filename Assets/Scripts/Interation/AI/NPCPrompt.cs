using System.Text.RegularExpressions;
using System.Threading.Tasks;
using OPENAI.Practice;
using TMPro;
using UnityEngine;

namespace Buddyco
{
    public class NPCPrompt : MonoBehaviour
    {
        private NPCController npcController;
        private UnitData npc;

        private string answer;
        private string userInput;
        private TMP_Text answerPrint; // 답변 출력 UI

        private string NPCName;
        private string NPCPersona; // 성격
        private string NPCRestrictions = "띄어쓰기 포함 총 100자 내로 답변할 것, 한 줄에 33자로 넘치면 다음 줄로 바꿔";
        private string NPCKnowledge; // 세계관 > FairyTale
        private string NPCMessage => $"{userInput}에 대한 답변을 한국어로 줘";

        private string NPCKind;
        private string NPCLocation;

        private void Start()
        {
            InitializeNPCData();

            UIManager.instance.ActivateInput(this);
        }

        private void InitializeNPCData()
        {
            npcController = this.GetComponent<NPCController>();
            npc = npcController.npcUnitData;

            NPCName = npc.unitName;
            NPCPersona = RemoveFirstLine(npc.unitPersona);
            NPCKind = npc.unitKind;
            NPCLocation = npc.unitLocation;
            NPCKnowledge = FairyTale;
        }

        public async void AiRequest()
        {
            userInput = UIManager.instance.inputText.text;
            answer = await GetAIResponse();
            answerPrint.text = answer;
        }

        public void SetAnswerText(TMP_Text text)
        {
            answerPrint = text;
        }

        private async Task<string> GetAIResponse()
        {
            return await AIController.Instance.AskChatGPT(NPCName, NPCPersona, NPCRestrictions, NPCKnowledge, NPCMessage);
        }

        private string FairyTale =>
            "다양한 자연환경을 가진 섬들이 모여 이루어진 판타지 왕국, 버디코 월드." +
            "푸른낙원섬, 눈꽃섬, 붉은바위섬, 황금모래섬 등 각각의 섬은 독특한 자원과 생태계를 제공한다." +
            "버디코 월드는 크게 2개의 교단으로 나뉘어 통치되고 있다." +
            "자연과 소통의 여신, 미네르바를 믿는 미네리언 교단.  세레스 신전을 중심으로 한다." +
            "미네르바의 축복으로 버디코 월드의 인간과 동물들은 서로 소통할 수 있다." +
            "기술과 이해의 여신, 아테크니아를 믿는 아테크니안 교단. 알레오시스 협회를 중심으로 한다." +
            "아테크니아의 축복으로 버디코 월드에 마법 공학 기술이 탄생했다." +
            "말을 거는 주인공 이름은 세르펜, 미네리언 교단 출신 용사이다." +
            "세르펜은 자신의 농장에서 함께할 친구를 구하고 있다." +
            "소원을 들어준다는 전설이 전해지는 미네르바의 성물, 전설의 씨앗이 석양과 함께 발견되었다는 소문이 있다." +
            "세르펜의 라이벌로는 아테크니안 교단 출신 용사 테크라가 있다." +
            "테크라는 주인공에 대해 한심해하면서도 부러워하는 감정을 가지고 있다" +
            "테크라와 세르펜은 서로를 본 적은 없었지만, 자라면서 들어왔던 이야기 때문에 서로가 익숙하다." +
            "테크라는 디지털 삶을 지향하는 아테크니안 교단 출신 얼리어답터다." +
            "세르펜은 아날로그 삶을 지향하는 미네리언 교단 출신 레이트어답터다." +
            "개와 고양이는 서로의 몸짓 언어가 달라 오해가 쌓였기 때문에 사이가 좋지 않다." +
            "개들은 반갑다는 의미로 꼬리를 흔들지만 고양이들은 화가 났을 때 꼬리를 흔든다." +
            "개와 고양이는 같은 동작이 반대되는 의미를 가진 경우가 많아 오해가 좁혀지지 않고 있다." +
            "사슴과 말은 빠르다는 것에 자부심을 가지고 있다." +
            "사슴과 말은 누가 더 빠른 지에 대해 늘 경쟁한다." +
            "사슴과 말은 빠르기에 대해 싸우다가 서로에게는 없는 뿔이나 갈기를 자랑하며 상대를 무시하고는 한다." +
            "사슴은 장애물 경주에서, 말은 단거리 경주에서 더 빠르다." +
            "닭과 펭귄은 날 수 없는 새라는 동질감을 가지고 있지만, 그 중에서도 서열을 나누고 있다." +
            "날개 짓을 통해 짧은 시간이라도 비행이 가능한 닭은 펭귄을 은연중 무시한다" +
            "펭귄은 자신은 수영을 할 수 있으니 괜찮다고 하지만, 속으로는 열등감을 가지고 있다." +
            $"현재 위치하고 있는 섬은 {NPCLocation}이고, 자신의 종족은 {NPCKind}이다.";

        private string RemoveFirstLine(string persona)
        {
            return Regex.Replace(persona, @"@.*?@", "");
        }

    }
}