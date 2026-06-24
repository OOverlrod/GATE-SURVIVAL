using UnityEngine;

namespace Seokmin.BT
{
    public class AIController : MonoBehaviour
    {
        public EnemyTargetScanner targetScanner;
        public EnemyFSMController fsmController;

        [Header("Behavior Tree")]
        [SerializeField] private BehaviorTree behaviorTree;

        private void Awake()
        {
            // 스캐너 자동 연결
            if (targetScanner == null) targetScanner = GetComponent<EnemyTargetScanner>();

            // ★ FSM 컨트롤러 자동 연결 (이 코드가 빠져서 null이었을 확률이 높습니다!)
            if (fsmController == null) fsmController = GetComponent<EnemyFSMController>();
        }

        private void Start()
        {
            if (behaviorTree != null)
            {
                behaviorTree.Setup();
            }
            else
            {
                Debug.LogWarning($"[{gameObject.name}] AIController에 BehaviorTree 에셋이 할당되지 않았습니다!");
            }
        }

        private void Update()
        {
            if (behaviorTree != null)
            {
                behaviorTree.UpdateTree(this);
            }
        }
    }
}