using UnityEngine;
using StateController;

public class ElementsControllerLv1 : MonoBehaviour
{
    public GameObject elementMesh;
    public AudioClip collectElementSound;

    private GameObject[] _elementsPrefabs;
    private Element[] _elementsMinds;
    private readonly float _elementYCoordinate = -0.6f;
    private readonly float _collisionDelta = 1.0f;


    public void StartPlay()
    {
        _elementsPrefabs = new GameObject[RootControllerLv1.ElementsState.Length];
        _elementsMinds = new Element[RootControllerLv1.ElementsState.Length];

        foreach (ElementEntity i in RootControllerLv1.ElementsState)
        {
            _elementsPrefabs[i.id] = Instantiate<GameObject>(elementMesh,
                new Vector3(i.posX, _elementYCoordinate, i.posZ), Quaternion.Euler(Vector3.zero));
            _elementsMinds[i.id] = _elementsPrefabs[i.id].GetComponent<Element>();
            _elementsMinds[i.id].ID = i.id;
            _elementsMinds[i.id].collected = CollectElement;
        }
    }
    public void CollectElement(int ID)
    {
        if (Mathf.Abs(_elementsPrefabs[ID].transform.position.x - RootControllerLv1.PlayerState.posX) < _collisionDelta &&
            Mathf.Abs(_elementsPrefabs[ID].transform.position.z - RootControllerLv1.PlayerState.posZ) < _collisionDelta)
        {
            AudioSource.PlayClipAtPoint(collectElementSound, transform.position);
            Destroy(_elementsPrefabs[ID]);

            PlayerEntity updatePlayerState = RootControllerLv1.PlayerState;
            ElementEntity[] oldElementsState = RootControllerLv1.ElementsState;

            if (oldElementsState[ID].type == ElementType.stones)
            {
                updatePlayerState.stones += oldElementsState[ID].amount;
                if (updatePlayerState.stones > 5) { updatePlayerState.stones = 5; }
            }
            else if (oldElementsState[ID].type == ElementType.takeoff)
            {
                updatePlayerState.takeoffs += oldElementsState[ID].amount;
                if (updatePlayerState.takeoffs > 5) { updatePlayerState.takeoffs = 5; }
            }
            RootControllerLv1.PlayerState = updatePlayerState;
            RootControllerLv1.CurrentGUIState = RootControllerLv1.GUIState.outOfDate;

            ElementEntity[] newElementsState = new ElementEntity[oldElementsState.Length - 1];
            GameObject[] newElementsPrefabs = new GameObject[_elementsPrefabs.Length - 1];
            Element[] newElementsMinds = new Element[_elementsMinds.Length - 1];
            int j = 0;
            for (int i = 0; i < oldElementsState.Length; i++)
            {
                if (i < ID)
                {
                    newElementsState[j] = oldElementsState[i];
                    newElementsPrefabs[j] = _elementsPrefabs[i];
                    newElementsMinds[j] = _elementsMinds[i];
                    j++;
                }
                else if (i > ID)
                {
                    newElementsState[j] = oldElementsState[i];
                    newElementsState[j].id--;
                    newElementsPrefabs[j] = _elementsPrefabs[i];
                    newElementsMinds[j] = _elementsMinds[i];
                    newElementsMinds[j].ID--;
                    j++;
                }
            }
            RootControllerLv1.ElementsState = newElementsState;
            _elementsPrefabs = newElementsPrefabs;
            _elementsMinds = newElementsMinds;
        }
    }
}
