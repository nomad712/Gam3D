using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;


public class AttributesManager : MonoBehaviour
{

    public bool isDead = false; 
    public GameObject gemPrefab;
    public int health;// Máu hiện tại của nhân vật
    public int attack; // Sát thương cơ bản
   // ====== ĐÒN CHÍ MẠNG (CRITICAL HIT) ======
    
    

    // Hệ số sát thương khi đánh chí mạng
    //  1.5 = damage tăng 150%
    public float critDamage = 1.5f;


    // Tỉ lệ đánh chí mạng
    // 0.5 = 50% khả năng ra đòn chí mạng
    public float critChance = 0.5f;


    // ====== NHẬN SÁT THƯƠNG ======


    // Hàm nhận sát thương
    // amount: lượng damage mà nhân vật bị trừ
    public void TakeDamage(int amount)
    {
        health -= amount;

        if (gameObject.CompareTag("Enemy"))
        {
            Slider slider = transform.GetChild(1)
                .GetChild(0)
                .GetComponent<Slider>();

            slider.value = health;

            if (health <= 0)
            {
                EnemyDie();
            }
        }
        else if (gameObject.CompareTag("Player"))
        {
            if (health <= 0)
            {
                PlayerDie();
            }
        }
    }

    void EnemyDie()
    
    // ====== GÂY SÁT THƯƠNG ======
    {
        // Nếu enemy đã chết rồi thì thoát hàm ngay, tránh chạy lại nhiều lần
        if (isDead) return;
        // Đánh dấu enemy đã chết
        isDead = true;


        // In log ra Console để debug: tên enemy + trạng thái Dead
        Debug.Log(gameObject.name + " Dead");


        // =======================
        // 0. TẮT AI (RẤT QUAN TRỌNG)
        // =======================


        // Lấy component EnemyController (script điều khiển AI)
        EnemyController enemyController = GetComponent<EnemyController>();
        // Nếu enemy có EnemyController thì tắt script này
        // → Ngăn AI tiếp tục di chuyển / tấn công sau khi chết
        if (enemyController != null)
            enemyController.enabled = false;


    // =======================
    // 1. TẮT NAVMESH AGENT
    // =======================
    // Lấy NavMeshAgent để dừng hệ thống pathfinding
        NavMeshAgent agent = GetComponent<NavMeshAgent>();
    // Kiểm tra enemy có dùng NavMeshAgent không
        if (agent != null)
        {
            // Dừng ngay việc di chuyển
            agent.isStopped = true;
            // Tắt hoàn toàn NavMeshAgent để tránh bug giật / trượt
            agent.enabled = false;
        }


    // =======================
    // 2. TẮT CHARACTER CONTROLLER
    // =======================


    // Lấy CharacterController (dùng cho va chạm và di chuyển)
        CharacterController cc = GetComponent<CharacterController>();


    // Nếu có thì tắt để enemy không còn tương tác vật lý
        if (cc != null)
            cc.enabled = false;


    // =======================
    // 3. TẮT COLLIDER
    // =======================


    // Lấy Collider chính của enemy
        Collider col = GetComponent<Collider>();


    // Tắt collider để:
    // - Không bị đánh thêm
    // - Không cản đường player
        if (col != null)
            col.enabled = false;


    // =======================
    // 4. BẬT ANIMATION CHẾT
    // =======================

    // 5. SPAWN GEM
        if (gemPrefab != null)
        {
            GameObject gem = Instantiate(
                gemPrefab,
                transform.position + Vector3.up * 0.5f,
                Quaternion.identity
            );
            gem.SetActive(true);
        }

    // Lấy Animator trong enemy hoặc trong các object con
        Animator animator = GetComponentInChildren<Animator>();


    // Kiểm tra enemy có Animator không
        if (animator != null)
        {
            // Tắt root motion để animation không kéo nhân vật di chuyển
            animator.applyRootMotion = false;


            // Set biến isDead = true để kích hoạt animation chết
            animator.SetBool("isDead", true);
        }


    // =======================
    // 6. HỦY ENEMY
    // =======================


    // Hủy enemy sau 2 giây
    // → Đủ thời gian cho animation chết chạy xong
        Destroy(gameObject, 2f);
    }



    // Hàm gây sát thương cho đối tượng khác
    // target: GameObject bị tấn công
    public void DealDamage(GameObject target)
    {
        // Lấy component AttributesManager của target
        // Dùng để truy cập máu và các chỉ số của target
        AttributesManager atm = target.GetComponent<AttributesManager>();


        // Nếu target không có AttributesManager
        // thì không thể gây damage → thoát hàm
        if (atm == null) return;


        // Khởi tạo damage ban đầu bằng attack cơ bản
        float totalDamage = attack;


        // Kiểm tra có ra đòn chí mạng hay không
        // Random.Range(0f, 1f) tạo số ngẫu nhiên từ 0 đến 1
        if (Random.Range(0f, 1f) < critChance)
        {
            // Nếu crit thì nhân damage lên theo hệ số crit
            totalDamage *= critDamage;


            // In log để biết đòn đánh là chí mạng
            Debug.Log("Critical Hit!");
        }


        // Truyền damage cuối cùng (đã tính crit nếu có)
        // Ép kiểu float → int trước khi trừ máu
        atm.TakeDamage((int)totalDamage);
    }

    void PlayerDie()
    {
        Debug.Log("Player Dead");

        var cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        foreach (var s in GetComponents<MonoBehaviour>())
        {
            if (s != this) s.enabled = false;
        }

        Animator anim = GetComponentInChildren<Animator>();
        if (anim != null)
        {
            anim.SetBool("isDead", true); // ✅ giống Enemy
        }

        var agent = GetComponent<NavMeshAgent>();
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
        }

        Destroy(gameObject, 3f);
    }
}
