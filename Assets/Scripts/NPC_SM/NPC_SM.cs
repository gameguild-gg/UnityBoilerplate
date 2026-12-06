using System;
using System.Collections.Generic;
using UnityEngine;

public class NPC_SM : MonoBehaviour
{
   private enum NPC_States { IDLE, CAUTIOUS,FLEEING,PATROLLING,FOLLOWING,DEAD}
    [SerializeField] private Base_NPC_State _initialState;

    private Dictionary<Type, Component> _cachedComponents;

    private void Awake()
    {
        CurrentState = _initialState;
    }

    public Base_NPC_State CurrentState { get; set; }

    private void Update()
    {
        CurrentState.Execute(this);
    }

    public new T GetComponent<T>() where T : Component
    {
        if (_cachedComponents.ContainsKey(typeof(T)))
            return _cachedComponents[typeof(T)] as T;

        var component = base.GetComponent<T>();
        if (component != null)
        {
            _cachedComponents.Add(typeof(T), component);
        }
        return component;
    }
}
