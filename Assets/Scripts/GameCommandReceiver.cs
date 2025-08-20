using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Buddyco.GameCommands
{
    //SendGameCommand의 서브클래스로부터 받은 지정된 GameCommandType에 적절한 GameCommandHandler 서브클래스를 호출하는 데 사용되는 클래스입니다.
    public class GameCommandReceiver : MonoBehaviour
    {
        Dictionary<GameCommandType, List<System.Action>> handlers = new Dictionary<GameCommandType, List<System.Action>>();

        public void Receive(GameCommandType e)
        {
            List<System.Action> callbacks = null;
            if (handlers.TryGetValue(e, out callbacks))
            {
                foreach (var i in callbacks) i();
            }
        }

        public void Register(GameCommandType type, GameCommandHandler handler)
        {
            List<System.Action> callbacks = null;
            if (!handlers.TryGetValue(type, out callbacks))
            {
                callbacks = handlers[type] = new List<System.Action>();
            }
            callbacks.Add(handler.OnInteraction);
        }

        public void Remove(GameCommandType type, GameCommandHandler handler)
        {
            handlers[type].Remove(handler.OnInteraction);
        }
    }
}
