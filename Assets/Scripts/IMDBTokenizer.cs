using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Newtonsoft.Json; // baixe via NuGetForUnity ou use JsonUtility para alternativa

public class IMDBTokenizer : MonoBehaviour
{
    // word_index vindo do Keras
    private Dictionary<string, int> wordIndex;

    // Configurações do modelo
    public int maxLen = 250;
    public int vocabOffset = 3;
    // IMDB do Keras reserva:
    // 0 = padding
    // 1 = start
    // 2 = unknown

    void Awake()
    {
        LoadWordIndex();
    }

    // =========================
    //   LOAD WORD INDEX
    // =========================
    private void LoadWordIndex()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "word_index.json");

        if (!File.Exists(path))
        {
            Debug.LogError("word_index.json não encontrado em StreamingAssets!");
            return;
        }

        string json = File.ReadAllText(path);
        wordIndex = JsonConvert.DeserializeObject<Dictionary<string, int>>(json);

        Debug.Log("Word index carregado: " + wordIndex.Count + " palavras.");
    }

    // =========================
    //   TOKENIZAÇÃO
    // =========================
    public int[] EncodeText(string text)
    {
        if (wordIndex == null)
        {
            Debug.LogError("Word index não carregado!");
            return null;
        }

        // Normalização simples ? igual ao keras IMDB
        text = text.ToLower();
        text = RemoveSpecialChars(text);

        string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        List<int> tokens = new List<int>();

        // O IMDB-Keras geralmente coloca 1 como "start token"
        tokens.Add(1);

        foreach (string w in words)
        {
            if (wordIndex.TryGetValue(w, out int idx))
                tokens.Add(idx + vocabOffset);
            else
                tokens.Add(2); // token desconhecido
        }

        return PadSequence(tokens, maxLen);
    }

    // =========================
    //   DATA CLEANING
    // =========================
    private string RemoveSpecialChars(string s)
    {
        char[] arr = s.ToCharArray();
        List<char> clean = new List<char>();

        foreach (char c in arr)
        {
            if (char.IsLetterOrDigit(c) || c == ' ')
                clean.Add(c);
        }

        return new string(clean.ToArray());
    }

    // =========================
    //   PAD SEQUENCE
    // =========================
    private int[] PadSequence(List<int> seq, int maxLen)
    {
        int[] result = new int[maxLen];

        // Preenchimento com zeros (padding)
        int start = Mathf.Max(0, seq.Count - maxLen);

        int j = 0;

        // Copia só o final da sequência (padding on the left)
        for (int i = start; i < seq.Count; i++)
        {
            if (j >= maxLen) break;
            result[j++] = seq[i];
        }

        return result;
    }
}
