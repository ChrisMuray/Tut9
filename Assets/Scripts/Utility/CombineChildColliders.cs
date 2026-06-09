using UnityEngine;

[RequireComponent(typeof(MeshCollider))]
public class CombineChildColliders : MonoBehaviour
{
    [ContextMenu("Combine Child Meshes into One Collider")]
    void Combine()
    {
        MeshFilter[] meshFilters = GetComponentsInChildren<MeshFilter>();
        CombineInstance[] combine = new CombineInstance[meshFilters.Length];

        int i = 0;
        while (i < meshFilters.Length)
        {
            // Skip the parent's own mesh filter if it doesn't have a mesh yet
            if (meshFilters[i].gameObject == this.gameObject && meshFilters[i].sharedMesh == null)
            {
                i++;
                continue;
            }

            combine[i].mesh = meshFilters[i].sharedMesh;
            // Convert child local space to parent local space
            combine[i].transform = transform.worldToLocalMatrix * meshFilters[i].transform.localToWorldMatrix;
            i++;
        }

        // Generate the massive combined mesh
        Mesh combinedMesh = new Mesh();
        combinedMesh.name = "Combined_Collider_Mesh";
        combinedMesh.CombineMeshes(combine, true, true);

        // Apply it directly to the parent Mesh Collider
        GetComponent<MeshCollider>().sharedMesh = combinedMesh;

        Debug.Log("Successfully baked all child geometry into the parent Mesh Collider!");
    }
}