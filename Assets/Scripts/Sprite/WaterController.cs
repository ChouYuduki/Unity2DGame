using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

[ExecuteAlways]
public class WaterController : MonoBehaviour
{
    private int cornerNum = 2;
    [SerializeField]
    private SpriteShapeController _shapeController;  // water shape controller
    [SerializeField, Header("WavePoint Objects")]
    private GameObject wavePointPref;
    [SerializeField, Header("WavePoint FatherObj")]
    private GameObject wavePoints;

    [SerializeField, Header("Wave Number")]
    [Range(1, 100)] private int wavesNum;
    private List<WaterSpring> springs = new();
    [Header("spring scale K")]
    public float springStiffness = 0.1f;
    [Header("dampingForce")]
    public float dampening = 0.03f;
    [Header("Scale spread, influencing near point")]
    public float spread = 0.006f;

    void Start()
    {
        
    }

    private void OnValidate()
    {
        StartCoroutine(CreateWaves());
    }
    IEnumerator CreateWaves()
    {
        foreach (Transform child in wavePoints.transform)
        {
            StartCoroutine(Destroy(child.gameObject));
        }
        yield return null;
        SetWaves();
        yield return null;
    }
    IEnumerator Destroy(GameObject obj)
    {
        yield return null;
        DestroyImmediate(obj);
    }

    private void SetWaves()
    {
        Spline waterSpline = _shapeController.spline; // 获取水形状的样条曲线
        int waterPointsCount = waterSpline.GetPointCount(); // 获取水形状的点数

        // 移除中间点，只保留边角的两个点
        // 每次移除第一个点，则第二个点成为新的第一个点
        for (int i = cornerNum; i < waterPointsCount - cornerNum; i++)
        {
            waterSpline.RemovePointAt(cornerNum);
        }

        Vector3 waterTopLeftCorner = waterSpline.GetPosition(1); // 水形状左上角的顶点位置
        Vector3 waterTopRightCorner = waterSpline.GetPosition(2); // 水形状右上角的顶点位置
        float waterWidth = waterTopRightCorner.x - waterTopLeftCorner.x; // 水形状的宽度

        float spacingPerWave = waterWidth / (wavesNum + 1); // 计算每个波浪之间的间隔
                                                              // 在水形状中添加波浪点
        for (int i = wavesNum; i > 0; i--)
        {
            int index = cornerNum;

            float xPosition = waterTopLeftCorner.x + (spacingPerWave * i);
            Vector3 wavePoint = new Vector3(xPosition, waterTopLeftCorner.y, waterTopLeftCorner.z);
            waterSpline.InsertPointAt(index, wavePoint);
            waterSpline.SetHeight(index, 0.1f);
            waterSpline.SetCorner(index, false);
            waterSpline.SetTangentMode(index, ShapeTangentMode.Continuous);
        }

        springs = new();
        for (int i = 0; i <= wavesNum + 1; i++)
        {
            int index = i + 1;

            Smoothen(waterSpline, index); // 平滑水形状的曲线

            GameObject wavePoint = Instantiate(wavePointPref, wavePoints.transform, false);
            wavePoint.transform.localPosition = waterSpline.GetPosition(index);

            WaterSpring waterSpring = wavePoint.GetComponent<WaterSpring>();
            waterSpring.Init(_shapeController);
            springs.Add(waterSpring);
        }
    }



    private void Smoothen(Spline waterSpline, int index)
    {
        Vector3 position = waterSpline.GetPosition(index);
        Vector3 positionPrev = position;
        Vector3 positionNext = position;
        if (index > 1)
        {
            positionPrev = waterSpline.GetPosition(index - 1); // get last point pos
        }
        if (index - 1 <= wavesNum)
        {
            positionNext = waterSpline.GetPosition(index + 1); // get next point pos
        }

        Vector3 forward = gameObject.transform.forward;

        float scale = Mathf.Min((positionNext - position).magnitude,
            (positionPrev - position).magnitude) * 0.33f;

        Vector3 leftTangent = (positionPrev - position).normalized * scale;
        Vector3 rightTangent = (positionNext - position).normalized * scale;

        SplineUtility.CalculateTangents(position, positionPrev, positionNext, forward, scale, out rightTangent, out leftTangent);

        waterSpline.SetLeftTangent(index, leftTangent); // 设置左切向量
        waterSpline.SetRightTangent(index, rightTangent); // 设置右切向量


    }

    private void FixedUpdate()
    {
        foreach (WaterSpring waterSpringComponent in springs)
        {
            waterSpringComponent.WaveSpringUpdate(springStiffness, dampening); // update spring effect
            waterSpringComponent.WavePointUpdate(); // 
        }

        UpdateSprings(); // 更新所有弹簧的速度

    }


    private void UpdateSprings()
    {
        int count = springs.Count;
        float[] left_deltas = new float[count];
        float[] right_deltas = new float[count];

        for (int i = 0; i < count; i++)
        {
            if (i > 0)
            {
                left_deltas[i] = spread * (springs[i].height - springs[i - 1].height);
                springs[i - 1].velocity += left_deltas[i];
            }
            if (i < springs.Count - 1)
            {
                right_deltas[i] = spread * (springs[i].height - springs[i + 1].height);
                springs[i + 1].velocity += right_deltas[i];
            }
        }
    }
    private void Splash(int index, float speed)
    {
        if (index >= 0 && index < springs.Count)
        {
            springs[index].velocity += speed;
        }
    }


}
