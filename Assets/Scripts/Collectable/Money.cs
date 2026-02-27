using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.AI;

public class Money : MonoBehaviour
{
    [HideInInspector] public int value;

    Animator animator;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void GetValue(int bounty)
    {
        value = bounty;
        animator.SetInteger("value", bounty);
    }
}
