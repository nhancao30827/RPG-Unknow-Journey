using UnityEngine;
using UnityEngine.AI;

namespace RPGCore
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class NPCPatrol : MonoBehaviour
    {
        public Transform pointA; // Điểm bắt đầu
        public Transform pointB; // Điểm kết thúc
        public float rotationSpeed = 5f; // Tốc độ quay (độ/giây)
        public float stoppingDistance = 0.5f; // Khoảng cách dừng trước điểm đích
        public float moveSpeed = 3f; // Tốc độ di chuyển

        private NavMeshAgent agent;
        private Transform targetPoint; // Điểm đích hiện tại (Point A hoặc Point B)
        private bool isRotating = false; // Trạng thái đang quay
        private Quaternion targetRotation; // Góc quay mục tiêu
        private Animator animator; // Để phát animation

        void Start()
        {
            // Lấy agent và Animator
            agent = GetComponent<NavMeshAgent>();
            animator = GetComponent<Animator>();

            // Cấu hình agent
            if (agent != null)
            {
                agent.speed = moveSpeed;
                agent.stoppingDistance = stoppingDistance;
            }


            targetPoint = pointA;
            if (targetPoint != null)
                agent.SetDestination(targetPoint.position);

            // Thiết lập animation ban đầu
            UpdateAnimation(true);
        }

        void Update()
        {
            if (isRotating)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

                // Kiểm tra xem đã quay xong chưa
                if (Quaternion.Angle(transform.rotation, targetRotation) < 1f)
                {
                    isRotating = false;
                    agent.isStopped = false; // Tiếp tục di chuyển
                    agent.SetDestination(targetPoint.position);
                    UpdateAnimation(true); // Phát animation di chuyển
                }
                return;
            }

            // Kiểm tra xem đã đến đích chưa
            if (!agent.pathPending && agent.remainingDistance <= stoppingDistance)
            {
                // Dừng di chuyển
                agent.isStopped = true;
                UpdateAnimation(false); // Phát animation đứng yên

                // Chuyển đổi điểm đích
                targetPoint = (targetPoint == pointA) ? pointB : pointA;

                // Tính góc quay để đối diện với điểm đích mới
                Vector3 directionToTarget = (targetPoint.position - transform.position).normalized;
                directionToTarget.y = 0; // Chỉ quay trên mặt phẳng ngang
                targetRotation = Quaternion.LookRotation(directionToTarget);
                isRotating = true; // Bắt đầu quay
            }
        }

        // Cập nhật animation dựa trên trạng thái di chuyển
        private void UpdateAnimation(bool isMoving)
        {
            if (animator != null)
            { }
            //animator.SetBool("IsMoving", isMoving);
        }
    }
}