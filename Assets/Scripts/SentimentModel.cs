using Unity.InferenceEngine;
using UnityEngine;

public class SentimentModel: MonoBehaviour
{
    [SerializeField]
    private ModelAsset m_model;
    private Worker m_worker;

    Tensor<int> m_input;

    void OnEnable()
    {
        var model = ModelLoader.Load(m_model);
        m_worker = new Worker(model, BackendType.CPU);

        // Cria o tensor de entrada — seu modelo usa input shape (1,250)
        m_input = new Tensor<int>(new TensorShape(1, 250));
    }
    public float Predict(int[] tokens250)
    {
        // Copia dados da entrada
        for (int i = 0; i < 250; i++)
            m_input[0, i] = tokens250[i];

        // Executa o modelo
        m_worker.Schedule(m_input);

        // Pega a saída (GPU tensor)
        var output = m_worker.PeekOutput() as Tensor<float>;

        // 🔥 NECESSÁRIO → baixar a saída para CPU
        var cpuTensor = output.ReadbackAndClone();

        // Agora podemos acessar os valores
        float result = cpuTensor[0, 0];

        // Liberar a cópia de CPU
        cpuTensor.Dispose();

        return result;
    }

    void OnDisable()
    {
        m_worker?.Dispose();
        m_input?.Dispose();
    }
}

