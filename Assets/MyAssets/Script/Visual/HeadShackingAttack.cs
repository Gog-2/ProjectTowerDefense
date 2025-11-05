using UnityEngine;

public class HeadShackingAttack : MonoBehaviour
{
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }
    public void ActiveWaveAnim(bool Status)
    {
        anim.SetBool("ActiveWave",Status);
    }
}
