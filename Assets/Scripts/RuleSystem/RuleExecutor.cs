    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    [System.Serializable]
    public class RuleEntry
    {
        [SerializeReference] 
        public ICondition condition; // ICondition 인터페이스 사용

        [SerializeReference] 
        public IAction action;       // IAction 인터페이스 사용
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
        public RuleEntry defaultAction;

        public void Interact()
        {
            bool executed = false; // once → executed로 의미 명확

            foreach (var rule in rules)
            {
                if (rule.condition.IsMet()) // interact() → IsMet()
                {
                    rule.action.Execute(); // interact() → Execute()
                    executed = true;
                    break;
                }
            }

            if (!executed)
            {
                defaultAction.action.Execute();
            }
        }
    }
