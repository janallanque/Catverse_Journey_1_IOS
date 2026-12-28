using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_WEBGL
using Playgama;
#endif

// Copia o progresso dos troféus entre o PlayerPrefs e o Storage do Bridge.
// Formato salvo na nuvem: total|id1|id2|...
public static class SalvarPlaygama
{
    private const string ChaveNuvem = "cats_trofeus";
    private const string ChaveTotal = "SaldoTotalTrofeusGlobal";
    private const string ChaveLista = "TROFEUS_IDS";
    private const string Prefixo = "TROFEU_COLETADO_ID_";

    public static void Salvar(string idTrofeu)
    {
        string lista = PlayerPrefs.GetString(ChaveLista, "");

        if (!("|" + lista + "|").Contains("|" + idTrofeu + "|"))
            lista = lista == "" ? idTrofeu : lista + "|" + idTrofeu;

        PlayerPrefs.SetString(ChaveLista, lista);
        PlayerPrefs.Save();

#if UNITY_WEBGL
        Bridge.storage.Set(ChaveNuvem, PlayerPrefs.GetInt(ChaveTotal, 0) + "|" + lista);
#endif
    }

    public static void Carregar(Action aoTerminar)
    {
#if UNITY_WEBGL
        Bridge.storage.Get(new List<string> { ChaveNuvem }, (bool success, List<string> data) =>
        {
            if (success && data != null && data.Count > 0 && !string.IsNullOrEmpty(data[0]))
            {
                string[] partes = data[0].Split('|');

                if (int.TryParse(partes[0], out int total))
                {
                    PlayerPrefs.SetInt(ChaveTotal, total);
                    PlayerManager.saldoTotalTrofeus = total;

                    for (int i = 1; i < partes.Length; i++)
                        PlayerPrefs.SetInt(Prefixo + partes[i], 1);

                    PlayerPrefs.SetString(ChaveLista, string.Join("|", partes, 1, partes.Length - 1));
                    PlayerPrefs.Save();
                }
            }

            aoTerminar?.Invoke();
        });
#else
        aoTerminar?.Invoke();
#endif
    }

    public static void Apagar()
    {
        foreach (string id in PlayerPrefs.GetString(ChaveLista, "").Split('|'))
            PlayerPrefs.DeleteKey(Prefixo + id);

        PlayerPrefs.DeleteKey(ChaveLista);
#if UNITY_WEBGL
        Bridge.storage.Delete(ChaveNuvem);
#endif
    }
}