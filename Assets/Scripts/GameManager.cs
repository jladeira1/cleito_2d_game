using UnityEngine;
using UnityEngine.SceneManagement;

// GameManager.cs
// Gerenciador central: guarda pontuação e vidas e reinicia a fase
// quando o jogador perde todas as vidas.
// Versão: Unity 6.3 LTS (6000.3)

public class GameManager : MonoBehaviour
{
    // ===== VARIÁVEIS ESTÁTICAS =====
    // "static": existe uma única cópia, acessível de qualquer script
    // pelo nome da classe (GameManager.pontuacao, GameManager.vidas).

    public static int pontuacao = 0;
    public static int vidas = 3;

    // Quantidade de vidas no início de cada partida.
    const int VIDAS_INICIAIS = 3;

    // ===== MÉTODOS ESTÁTICOS =====

    // Soma pontos à pontuação total.
    public static void AdicionarPontos(int valor)
    {
        pontuacao += valor;
        Debug.Log("Pontuação: " + pontuacao);
    }

    // Desconta uma vida e reinicia a fase se as vidas acabarem.
    public static void PerderVida()
    {
        vidas--;
        Debug.Log("Vidas restantes: " + vidas);

        if (vidas <= 0)
        {
            ReiniciarJogo();
        }
    }

    // Zera os valores e recarrega a cena atual.
    static void ReiniciarJogo()
    {
        pontuacao = 0;
        vidas = VIDAS_INICIAIS;

        // A cena precisa estar na Scene List do Build Profile (File > Build Profiles).
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
