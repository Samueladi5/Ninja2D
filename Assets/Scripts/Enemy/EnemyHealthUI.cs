using UnityEngine;

public class EnemyHealthUI : MonoBehaviour
{
    [Header("Referensi")]
    public EnemyHealth enemyHealth;

    [Header("Pengaturan UI")]
    public GameObject[] heartIcons; 
    public GameObject healthBarRoot; 

    private void OnEnable()
    {
        if (enemyHealth != null)
            enemyHealth.OnHealthChanged += UpdateHearts;
    }

    private void OnDisable()
    {
        if (enemyHealth != null)
            enemyHealth.OnHealthChanged -= UpdateHearts;
    }

    private void UpdateHearts(int currentHealth, int maxHealth)
    {
        for (int i = 0; i < heartIcons.Length; i++)
        {
            if (i < currentHealth)
            {
                heartIcons[i].SetActive(true);  
            }
            else
            {
                heartIcons[i].SetActive(false); 
            }
        }

        if (currentHealth <= 0)
        {
            healthBarRoot.SetActive(false);
        }
    }

    private void LateUpdate()
    {
        transform.rotation = Quaternion.identity;

        Vector3 parentScale = transform.parent.localScale;
        transform.localScale = new Vector3(
            Mathf.Sign(parentScale.x) * Mathf.Abs(transform.localScale.x),
            transform.localScale.y,
            transform.localScale.z
        );
    }
}