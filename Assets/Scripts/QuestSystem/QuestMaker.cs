using System;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace Buddyco
{
    public class QuestMaker : MonoBehaviour
    {
        private NPCController npcController;
        private UnitData npcData;
        private string npcName;
        private int npcPropensity;
        private string npcKind;
        private string npcPersona;

        private QuestData questData;
        private string questName;
        private string startDialogue;
        private string completedDialogue;
        private string targetID;
        private int requiredAmount;
        private int reward;

        private QuestNPC questNPC;

        private void Start()
        {
            npcController = GetComponent<NPCController>();
            npcData = npcController.npcUnitData;
            npcName = npcData.unitName;
            npcPropensity = npcData.unitPropensity;
            npcKind = npcData.unitKind;
            npcPersona = npcData.unitPersona;

            questNPC = GetComponent<QuestNPC>();
            QuestMaking();
        }

        private void QuestMaking()
        {
            questData = ScriptableObject.CreateInstance<QuestData>();

            GetQuestData(npcPersona, npcPropensity);

            // 기본 정보
            string cleanedQuestName = questName.Replace("?", "").Replace(" ", "_");
            questData.questID = $"{npcName}_{cleanedQuestName}";
            questData.questName = questName;
            questData.questDescription = $"{targetID} 수집하기";

            // NPC 정보
            questData.questGiverID = npcName;
            questData.questReceiverID = npcName;

            // 대화 내용
            questData.questStartDialogue = startDialogue;
            questData.questInProgressDialogue = startDialogue;
            questData.questCompletedDialogue = completedDialogue;

            // 목표
            questData.targetID = targetID;
            questData.requiredAmount = requiredAmount;

            // 보상
            GetQuestReward(npcKind);
            questData.friendReward = reward;

            // 파일 저장 경로 설정
            string baseFileName = $"{npcName}_{cleanedQuestName}";
            string path = $"Assets/Resources/QuestData/{baseFileName}";
            string filePath = path + ".asset";
            // 덮어쓰기
            if (AssetDatabase.LoadAssetAtPath<QuestData>(filePath) != null)
            {
                AssetDatabase.DeleteAsset(filePath);
            }

            // 유니티 에셋으로 파일 저장
            AssetDatabase.CreateAsset(questData, filePath);
            AssetDatabase.SaveAssets();


            // questData 정보를 questNPC에 연결
            questNPC.availableQuest = questData;
        }

        private int GetQuestReward(string kind)
        {
            switch (kind)
            {
                case "닭": reward = 0; break;
                case "사슴": reward = 1; break;
                case "개": reward = 2; break;
                case "말": reward = 3; break;
                case "고양이": reward = 4; break;
                case "펭귄": reward = 5; break;
                case "호랑이": reward = 6; break;
            }

            return reward;
        }

        private void GetQuestData(string npcPersona, int npcPropensity)
        {
            RandomQuestData(npcPropensity);

            switch (ExtractPersona(npcPersona))
            {
                case "자신감 넘치는 스타 연예인":
                    questName = "스타!와 친구되는 법";
                    startDialogue = $"나같은 스타~와 친구가 되고 싶다고? {targetID} {requiredAmount}개를 가져오면 생각해볼게!";
                    completedDialogue = "뭐야뭐야~ 정말 구해온거야? 아이참 이러면 너한테 갈 수밖에 없지~ 잘 받을게!";
                    break;
                case "활기넘치는 긍정 먹보":
                    questName = "너! 내 친구가 돼라!";
                    startDialogue = $"있지, 있지! 너 내 친구가 되지 않을래? {targetID} {requiredAmount}개만 가져다 주면 되는데!";
                    completedDialogue = "얏호! 너무 고마워!! 우리 오늘부터 1일이야! 메가 베스트 프렌드!";
                    break;
                case "비관적이고 소심한데 착한 겁쟁이":
                    questName = "방구석 버섯 소환법";
                    startDialogue = $"나같은 거와 친구가 되고 싶다고..? 왜…? {targetID} {requiredAmount}개를 가져다주면 믿어줄게..";
                    completedDialogue = "정말이었어? 진짜였단말이야? 어..훌쩍! ..나랑.. 친구해줘서.. 고마워..!";
                    break;
                case "무뚝뚝한 츤데레":
                    questName = "마 친구 아이가";
                    startDialogue = $"…남사스럽게 뭘 그런걸 말로 하냐. {targetID} {requiredAmount}개 가져다 도. 그럼 해줄게.";
                    completedDialogue = "하란다고 진짜 해오나. 그런거 안해도 된다. 가져다 준 건 여다둬라.. 친구야.";
                    break;
                case "상냥한 사랑꾼 시인":
                    questName = "봄~ 봄~ 봄~ 봄이 왔네요~";
                    startDialogue = $"어머, 정말? 나와 친구가 되고 싶다고? 나야 좋지~ 다만 지금은 바빠서.. {targetID} {requiredAmount}개만 부탁해도 될까?";
                    completedDialogue = "부탁 들어줘서, 고마워! 네 덕분에 오늘 하루가 행복해졌어~ 앞으로 필요한 거 있으면 얘기해줘~!";
                    break;
                case "성숙하고 매너있는 비즈니스맨":
                    questName = "비즈니스 프렌드 퍼포먼스?";
                    startDialogue = $"친구가 되고 싶다고 하셨습니까? 그럼 {targetID} {requiredAmount}개 부탁드리겠습니다.";
                    completedDialogue = "요구사항을 들어주셨군요. 감사합니다. 앞으로 좋은 친구관계 부탁드립니다. 다음엔 농장에서 뵙죠.";
                    break;
                case "자신감 넘치고 연예인병 걸린 스타":
                    questName = "수발은 미리미리!";
                    startDialogue = $"친구가 되고 싶다고? 하! 그럼 {targetID} {requiredAmount}개. …설마 미리 준비 안 해뒀어? 뭐해! 얼른 안가고?!";
                    completedDialogue = "늦어! 조금만 더 늦었으면, 나 기절할 뻔 했잖아~ 어휴.. 나니까 널 친구로 받아주는거야~ 뭐해? 얼른 안모시고?";
                    break;
                case "활기넘치는 운동광":
                    questName = "육식파 에너자이저";
                    startDialogue = $"자네, 운동 같이 하지 않겠는가?! 근육!! 아름다운 라인!! 비법이 궁금하다면 {targetID} {requiredAmount}개를 가져다주게!!";
                    completedDialogue = "고맙군!!!! 자네 덕분에 더욱 강해졌어!!!! 하!하!하! 상쾌한 아침! 점심! 저녁! 오늘부터 운동도 같이 하지!!";
                    break;
                case "비관적이고 기운없는 게으른 먹보":
                    questName = "비가 오는 날도 해가 뜬 날도";
                    startDialogue = $"… 친구…? 그래 뭐… 왜 하려는지는 모르겠지만, {targetID} {requiredAmount}개 가져다주면 해줄게..";
                    completedDialogue = "진짜 왔네.. 그래 뭐.. 너도 곧 날 버리겠지만… 얼마나 갈까..? 하..";
                    break;
                case "무뚝뚝한 군대 교관":
                    questName = "본 교관은.";
                    startDialogue = $"여기서 친구는 사치입니다. 용사는 {targetID} {requiredAmount}개 가져옵니다. 빨리빨리 움직입니다.";
                    completedDialogue = $"{targetID} {requiredAmount}개 확인하고 복명복창 합니다. 앞으로 용사는 본 교관 밑에서 함께합니다.";
                    break;
                case "상냥한데 어딘가 무서운 복수자":
                    questName = "친절한 친구씨";
                    startDialogue = $"친구? 저는 좋아요. 다만, {targetID} {requiredAmount}개가 필요해요.";
                    completedDialogue = $"{targetID} {requiredAmount}개를 가져왔군요. 고마워요. 앞으로 잘 부탁드려요.";
                    break;
                case "성숙하게 유혹적으로 이끄는 매력쟁이":
                    questName = "친구의 50가지 그림자";
                    startDialogue = $"친구? 그렇다면 내 세상의 시작과 끝은 너와 함께면 좋겠어. 다만.. 그러려면 {targetID} {requiredAmount}개가 필요 하겠는 걸?";
                    completedDialogue = $"{targetID} {requiredAmount}개를 가져왔네. 좋아. 앞으로도 네가 원하는 대로, 나를 바꿔 주겠어?";
                    break;
            }
        }

        public static string ExtractPersona(string input)
        {
            // 패턴: "@...@ " 다음에 나오는 "[^,]+" (쉼표 전까지) 문구를 추출
            string pattern = @"@\s*[^@]*@\s*([^,]+)";
            Match match = Regex.Match(input, pattern);

            if (match.Success)
            {
                return match.Groups[1].Value.Trim();
            }

            return "설명을 찾을 수 없음";
        }

        private void RandomQuestData(int npcPropensity)
        {
            string[] items = { "사과", "토마토", "생선" };

            if (npcPropensity > 0) { targetID = items[UnityEngine.Random.Range(0, items.Length)]; requiredAmount = UnityEngine.Random.Range(3, 11); }
            else { targetID = "고기"; requiredAmount = UnityEngine.Random.Range(1, 6); }
        }
    }
}