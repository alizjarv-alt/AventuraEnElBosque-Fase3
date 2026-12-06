using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

namespace Gamekit2D
{
    public class InputDisplayUI : MonoBehaviour
    {
        private void OnEnable()
        {
            TextMeshProUGUI textUI = GetComponent<TextMeshProUGUI>();
            if (PlayerInput.Instance == null)
            {
                textUI.SetText("## ERROR ## No se detectó PlayerInput");
                return;
            }

            StringBuilder builder = new StringBuilder();

            builder.AppendFormat("{0} - Moverse a la izquierda\n", PlayerInput.Instance.Horizontal.negative.ToString());
            builder.AppendFormat("{0} - Moverse a la derecha\n", PlayerInput.Instance.Horizontal.positive.ToString());
            builder.AppendFormat("{0} - Mirar hacia arriba\n", PlayerInput.Instance.Vertical.positive.ToString());
            builder.AppendFormat("{0} - Agacharse\n", PlayerInput.Instance.Vertical.negative.ToString());
            builder.AppendFormat("{0} - Saltar\n", PlayerInput.Instance.Jump.key.ToString());
            builder.AppendFormat("{0} - Disparar arma a distancia\n", PlayerInput.Instance.RangedAttack.key.ToString());
            builder.AppendFormat("{0} - Ataque cuerpo a cuerpo\n", PlayerInput.Instance.MeleeAttack.key.ToString());
            builder.AppendFormat("{0} - Menú de pausa\n", PlayerInput.Instance.Pause.key.ToString());

            textUI.SetText(builder);
        }
    }
}
