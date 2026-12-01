using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Goal : MonoBehaviour
{
    private int _enemyScore = 0;
    [SerializeField] private TMP_Text _EnemyScoreText;
    // Start is called before the first frame update
    void Start()
    {
        

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Football ball))
        {
            _enemyScore += 1;
            _EnemyScoreText.text = _enemyScore.ToString();
            print("GOAL!!");
        }
    }
}