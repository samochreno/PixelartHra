using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(PixelSnapper))]
public class NPCPath : MonoBehaviour 
{
    private Animator anim;
    public float speed;

    [System.Serializable]
    private class Point
    {
        public Vector3 targetPos;
        [HideInInspector] public int pointID;
    }

    [SerializeField] private Point[] points;
    private Point currentPoint;
    private PixelSnapper pixelSnapper;
    private Vector3 dirNormalized;
    private Point lastPoint;
    [SerializeField] private UnityEvent onEndPath;
    [SerializeField] private bool doEndCutscene;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        pixelSnapper = GetComponent<PixelSnapper>();

        for(int i = 0; i < points.Length; i += 1)
        {
            points[i].pointID = i;
            lastPoint = points[i];
        }
    }

    private void FixedUpdate()
    {
        if(currentPoint != null)
        {
            if(Vector3.Distance(currentPoint.targetPos, transform.position) <= speed / 20)
            {
                try
                {
                    transform.position = currentPoint.targetPos;
                    pixelSnapper.PixelSnap();

                    dirNormalized = (points[currentPoint.pointID + 1].targetPos - transform.position).normalized;
                    currentPoint = points[currentPoint.pointID + 1];
                }
                catch
                {
                    EndPath();
                }
            }
            else
            {
                transform.position = transform.position + dirNormalized * speed * Time.deltaTime;
            }

            anim.SetFloat("Horizontal", dirNormalized.x);
            anim.SetFloat("Vertical", dirNormalized.y);
        }
    }
    
    public void StartPath()
    {
        dirNormalized = (points[0].targetPos - transform.position).normalized;
        currentPoint = points[0];
        anim.SetBool("isMoving", true);
        Global.gameState = GameState.Cutscene;
    }

    private void EndPath()
    {
        currentPoint = null;
        anim.SetBool("isMoving", false);
        transform.position = lastPoint.targetPos;
        pixelSnapper.PixelSnap();

        if(onEndPath != null) onEndPath.Invoke();
        if(doEndCutscene == true) Global.gameState = GameState.Overworld;
    }
}
