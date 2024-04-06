using UnityEngine;
using Ares;

public class MindBurstEffect : InstantiationEffectInstance
{
    [SerializeField] private Vector3 moveSpeed;
    [SerializeField] private float scaleSpeed;

    public override void OnSpawned<T>(Actor caster, Actor[] targets, T origin)
    {
        base.OnSpawned(caster, targets, origin);

        transform.rotation = caster.transform.rotation;
    }

    private void Update()
    {
        transform.Translate(moveSpeed * Time.deltaTime, Space.Self);
        transform.localScale = transform.localScale * (1f + scaleSpeed * Time.deltaTime); //exponential
    }
}
