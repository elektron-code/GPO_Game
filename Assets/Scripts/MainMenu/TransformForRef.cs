using System;
using UnityEngine;

public class TransformForRef : MonoBehaviour
{
    [SerializeField] private GameObject Ref;
    [SerializeField] private int diraction = 1;
    private Vector3 refRotate;
    private Vector3 refOldRotate;
    void Start()
    {
        refRotate = new Vector3(Ref.transform.localRotation.x, Ref.transform.localRotation.y, Ref.transform.localRotation.z);
        refOldRotate = refRotate;
    }

    void Update()
    {
        refRotate = new Vector3(Ref.transform.localRotation.x, Ref.transform.localRotation.y, Ref.transform.localRotation.z);

        if (refRotate - refOldRotate != Vector3.zero)
        {
            float offset = refRotate.magnitude - refOldRotate.magnitude;
            transform.position = transform.position + new Vector3(0, offset*100 * diraction, 0);
        }

        refOldRotate = refRotate;
    }
}
