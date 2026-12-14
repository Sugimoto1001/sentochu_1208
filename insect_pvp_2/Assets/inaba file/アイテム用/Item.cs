using UnityEngine;

public class Item : MonoBehaviour
{

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // collision.gameObject Ç≈Ç‘Ç¬Ç©Ç¡ÇΩëäéËÇÃèÓïÒÇéÊìæÇ∑ÇÈ
        if (collision.gameObject.CompareTag("1P"))
        {
            PlayerController player1P_kabuto = collision.gameObject.GetComponent<PlayerController>();
            Player1PController_kamakiri player1P_kama = collision.gameObject.GetComponent<Player1PController_kamakiri>();
            Player1PController_kuwagata player1P_kuwa = collision.gameObject.GetComponent<Player1PController_kuwagata>();
            Player1PController_batta player1P_batta = collision.gameObject.GetComponent<Player1PController_batta>();
            Player1PController_hati player1P_hati = collision.gameObject.GetComponent<Player1PController_hati>();
            Player1PController_kumo player1P_kumo = collision.gameObject.GetComponent<Player1PController_kumo>();


            if (player1P_kabuto != null)
            { 
                player1P_kabuto.growthTimer = 0;
            }

            if (player1P_kama != null)
            {
                player1P_kama.growthTimer = 0;
            }

            if (player1P_kuwa != null)
            {
                player1P_kuwa.growthTimer = 0;
            }

            if (player1P_batta != null)
            {
                player1P_batta.growthTimer = 0;
            }

            if (player1P_hati != null)
            {
                player1P_hati.growthTimer = 0;
            }

            if (player1P_kumo != null)
            {
                player1P_kumo.growthTimer = 0;
            }

            // ÉAÉCÉeÉÄÇè¡ñ≈Ç≥ÇπÇÈ
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("2P"))
        {
            Player2PController player2P_kabuto = collision.gameObject.GetComponent<Player2PController>();
            Player2PController_kamakiri player2P_kama = collision.gameObject.GetComponent<Player2PController_kamakiri>();
            Player2PController_kuwagata player2P_kuwa = collision.gameObject.GetComponent<Player2PController_kuwagata>();
            Player2PController_batta player2P_batta = collision.gameObject.GetComponent<Player2PController_batta>();
            Player2PController_hati player2P_hati = collision.gameObject.GetComponent<Player2PController_hati>();
            Player2PController_kumo player2P_kumo = collision.gameObject.GetComponent<Player2PController_kumo>();

            if (player2P_kabuto != null)
            {
                player2P_kabuto.growthTimer = 0;
            }

            if (player2P_kama != null)
            {
                player2P_kama.growthTimer = 0;
            }

            if (player2P_kuwa != null)
            {
                player2P_kuwa.growthTimer = 0;
            }

            if (player2P_batta != null)
            {
                player2P_batta.growthTimer = 0;
            }

            if (player2P_hati != null)
            {
                player2P_hati.growthTimer = 0;
            }

            if (player2P_kumo != null)
            {
                player2P_kumo.growthTimer = 0;
            }
            Destroy(gameObject);
        }
    }
}
