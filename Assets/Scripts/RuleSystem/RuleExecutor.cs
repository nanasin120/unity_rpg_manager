    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    [System.Serializable]
    public class RuleEntry
    {
        [SerializeReference] 
        public ICondition[] condition; // ICondition 인터페이스 사용

        [SerializeReference] 
        public IAction[] actions;       // IAction 인터페이스 사용
    }

    public interface IInteractable
    {
        void Interact(); // 인터페이스에서는 public 생략 가능
    }

    public class RuleExecutor : MonoBehaviour, IInteractable
    {
        [Header("Rules to Evaluate")]
        public RuleEntry[] rules;

        [Header("Default Action if No Rule Matches")]
        public IAction[] defaultAction;

        public void Interact()
        {
            bool executed = false; // once → executed로 의미 명확

            foreach (var rule in rules)
            {
                bool chk = true;
                foreach(var condition in rule.condition) { // 모든 조건 확인
                    if (!condition.IsMet()) { // 조건이 하나라도 맞지 않은 경우
                        chk = false; // 행동 못하게 chk를 false로 해둠
                        break;
                    }
                }

                if (chk) {
                    if(rule.actions.Length == 0) Debug.Log("행동이 없습니다.");
                    else rule.actions[0].Execute(); 
                    
                    executed = true;
                    break;
                }
            }

            if (!executed)
            {
                if(defaultAction.Length == 0) Debug.Log("행동이 없습니다.");
                else defaultAction[0].Execute();
            }
        }
    }
