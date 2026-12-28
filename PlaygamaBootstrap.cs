// O plugin da Playgama só existe quando a plataforma ativa é Web.
#if UNITY_WEBGL
using System.Collections;
using UnityEngine;
using Playgama;
using Playgama.Modules.Platform;

// Coloque em Assets/Scripts. Não precisa arrastar para nenhum objeto:
// ele se cria sozinho quando o jogo abre e continua vivo entre as cenas.
public class PlaygamaBootstrap : MonoBehaviour
{
    private bool isPaused;
    private float previousTimeScale = 1f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        GameObject go = new GameObject("PlaygamaBootstrap");
        DontDestroyOnLoad(go);
        go.AddComponent<PlaygamaBootstrap>();
    }

    private IEnumerator Start()
    {
        // Estado inicial do áudio (o evento só avisa mudanças)
        OnAudioStateChanged(Bridge.platform.isAudioEnabled);

        Bridge.platform.audioStateChanged += OnAudioStateChanged;
        Bridge.platform.pauseStateChanged += OnPauseStateChanged;

        // Carrega o progresso salvo antes de liberar o jogo
        bool carregado = false;
        SalvarPlaygama.Carregar(() => carregado = true);
        yield return new WaitUntil(() => carregado);

        // Espera a primeira cena (Menu) ser desenhada
        yield return null;
        yield return new WaitForEndOfFrame();

        Bridge.platform.SendMessage(PlatformMessage.GameReady);
    }

    private void OnAudioStateChanged(bool isEnabled)
    {
        AudioListener.volume = isEnabled ? 1f : 0f;
    }

    private void OnPauseStateChanged(bool paused)
    {
        if (paused == isPaused) return;
        isPaused = paused;

        if (paused)
        {
            // Guarda o valor para não despausar o seu menu de pausa
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = previousTimeScale;
        }

        AudioListener.pause = paused;
    }

    private void OnDestroy()
    {
        Bridge.platform.audioStateChanged -= OnAudioStateChanged;
        Bridge.platform.pauseStateChanged -= OnPauseStateChanged;
    }
}
#endif