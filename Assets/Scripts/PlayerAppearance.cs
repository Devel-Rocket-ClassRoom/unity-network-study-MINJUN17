using Unity.Netcode;
using UnityEngine;

public class PlayerAppearance : NetworkBehaviour
{
    private readonly NetworkVariable<int> m_CharcterIndex = new NetworkVariable<int>();
    public GameObject[] m_Variants;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            m_CharcterIndex.Value = (int)(OwnerClientId % (ulong)m_Variants.Length);
        }
        m_CharcterIndex.OnValueChanged += OnIndexChanged;
        ApplyAppearance(m_CharcterIndex.Value);
    }

    public override void OnNetworkDespawn()
    {
        m_CharcterIndex.OnValueChanged -= OnIndexChanged;
    }

    private void OnIndexChanged(int prev, int current)
    {
        ApplyAppearance(m_CharcterIndex.Value);
    }
    private void ApplyAppearance(int index)
    {
        for(int i = 0; i < m_Variants.Length; ++i)
        {
            m_Variants[i].SetActive(i == index);
        }
    }
}
