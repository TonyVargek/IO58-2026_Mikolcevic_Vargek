using UnityEngine;

public class Settlement : MonoBehaviour
{
    //private Renderer modelRenderer;

    public Player Owner { get; set; }

    public bool IsCity { get; private set; }

    public HexVertex Vertex;


    [SerializeField] private Settlement redCityPrefab;
    [SerializeField] private Settlement blueCityPrefab;
    [SerializeField] private Settlement whiteCityPrefab;
    [SerializeField] private Settlement orangeCityPrefab;

    //private void Awake()
    //{
    //    modelRenderer = GetComponentInChildren<Renderer>();
    //}
//
    //public void UpdateColor()
    //{
    //    modelRenderer.material.color = Owner.UnityColor;
    //}

    private void OnMouseDown()
    {
        Vertex?.HandleClick();
    }

    private Settlement GetCityPrefab()
    {
        return Owner.PlayerColor switch
        {
            PlayerColor.Red => redCityPrefab,
            PlayerColor.Blue => blueCityPrefab,
            PlayerColor.White => whiteCityPrefab,
            PlayerColor.Orange => orangeCityPrefab,
            _ => null
        };
    }

    public void UpgradeToCity()
    {
        if (IsCity)
            return;

        if (GameManager.Instance.CurrentState != TurnState.Building)
        {
            Debug.Log("You cannot upgrade to a city right now.");
            return;
        }

        Settlement cityPrefab = GetCityPrefab();

        if (cityPrefab == null)
        {
            Debug.LogError(
                $"No city prefab assigned for {Owner.PlayerColor}");
            return;
        }

        IsCity = true;

        Settlement city = Instantiate(
            cityPrefab,
            transform.position,
            Quaternion.Euler(
                transform.eulerAngles.x - 90f,
                transform.eulerAngles.y,
                transform.eulerAngles.z + 180f));

        city.Owner = Owner;
        city.Vertex = Vertex;
        city.IsCity = true;

        Vertex.Settlement = city;

        Destroy(gameObject);
    }
}