using UnityEngine;

public class SpownManager : MonoBehaviour
{
    // 生成スパンを計測するタイマー
    private float SpownTimer;
    // 生成ダイス
    private int SpownDice;
    // ブロック生成確率
    private int BlockSpownPercent = 70;
    // デバフ生成確率
    private int ItemSpownPercent;

    public GameObject blockPrefab_;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 生成タイマーの初期化
        SpownTimer = 0.0f;
    }

    // Update is called once per frame
    void Update()
    {
        SpownTimer -= Time.deltaTime;

        // 11秒ごとにブロックを生成する
        if (SpownTimer <= 0)
        {
            for (int i = 0; i < 6; i++)
            {
                SpownDice = Random.Range(0, 100);

                if (SpownDice <= BlockSpownPercent)
                {
                    // Blockプレハブから新しいインスタンスを生成
                    GameObject block = Instantiate(blockPrefab_);
                    // Blockの生成場所を設定する
                    Vector3 position = new Vector3(-7.5f + (3.0f * i), 7.0f, 0.0f);
                    block.transform.position = position;
                }
            }

            SpownTimer = 11.0f;
        }
    }
}