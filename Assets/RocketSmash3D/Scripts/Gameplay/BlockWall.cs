using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace RocketSmash
{
    public class BlockWall : MonoBehaviour
    {
        [HideInInspector]
        public bool m_ActivatedBlocks = false;
        public bool m_IsFinalBlock = false;
        // Start is called before the first frame update
        void Start()
        {
            m_ActivatedBlocks = false;
        }

        // Update is called once per frame
        void Update()
        {
            if (!m_ActivatedBlocks)
            {
                if (Player.m_Main.m_CurrentRocket != null)
                {
                    float ditance = Mathf.Abs(transform.position.z - Player.m_Main.m_CurrentRocket.transform.position.z);
                    if (ditance <= 1)
                    {
                        if (m_IsFinalBlock)
                        {
                            Player.m_Main.m_CurrentRocket.Explode();
                            Player.m_Main.StopCamera();
                            GameControl.Current.HandleWin();
                        }
                        else
                        {
                            EnableBlocks();
                        }
                        m_ActivatedBlocks = true;

                    }
                }
            }
        }

        public void EnableBlocks()
        {
            if (ExplosionSettings.Instance == null) return; // Safety check

            Rigidbody[] m_Blocks = GetComponentsInChildren<Rigidbody>();
            Vector3 explosionPosition = transform.position;

            float explosionForce = ExplosionSettings.Instance.m_ExplosionForce;
            float explosionRadius = ExplosionSettings.Instance.m_ExplosionRadius;
            float randomness = ExplosionSettings.Instance.m_Randomness;

            foreach (Rigidbody block in m_Blocks)
            {
                block.isKinematic = false;
                Vector3 randomDirection = Random.insideUnitSphere * randomness;
                block.AddExplosionForce(explosionForce, explosionPosition + randomDirection, explosionRadius, 1.0f, ForceMode.Impulse);
            }

            Player.m_Main.m_Score += m_Blocks.Length;
        }
    }
}