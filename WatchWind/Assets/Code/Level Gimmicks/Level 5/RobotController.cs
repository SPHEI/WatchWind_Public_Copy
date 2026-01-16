using UnityEngine;
using System.Collections;

/// <summary>
/// Handles the movement and visuals of the robot that races the player.
/// </summary>
public class RobotController : MonoBehaviour
{
    /// <summary>
    /// The animator of the robot.
    /// </summary>
    [SerializeField]private Animator anim;
    /// <summary>
    /// The rigidbody of the robot.
    /// </summary>
    [SerializeField]private Rigidbody rb;

    /// <summary>
    /// The starting point for the race.
    /// </summary>
    [SerializeField]private Vector3 origin;
    /// <summary>
    /// The end point for the race.
    /// </summary>
    [SerializeField]private Vector3 target;

    /// <summary>
    /// The speed the robot should move at during the race.
    /// </summary>
    [SerializeField]private float forwardSpeed;
    /// <summary>
    /// The speed the robot should move at when going back to the start.
    /// </summary>
    [SerializeField]private float backSpeed;

    /// <summary>
    /// The rotation of the robot during the race.
    /// </summary>
    [SerializeField]private float forwardRot;
    /// <summary>
    /// The rotation of the robot when going back to the start.
    /// </summary>
    [SerializeField]private float backRot;

    /// <summary>
    /// The audio source playing the walking noise.
    /// </summary>
    [SerializeField]private AudioSource a;

    /// <summary>
    /// Determines whether the robot should be racing or going back to the start.
    /// </summary>
    public bool goToEnd;
    /// <summary>
    /// The value of goToEnd last frame.
    /// </summary>
    private bool lastGoToEnd;

    /// <summary>
    /// Current rotation of the robot.
    /// </summary>
    private float targetRot = 90;

    /// <summary>
    /// The distance to the target point last frame.
    /// </summary>
    private float lastDistance = 999;

    /// <summary>
    /// Determines whether the walking audio should be playing.
    /// </summary>
    private bool canThump = true;

    /// <summary>
    /// Moves the robot to the specified target at the specified speeds.
    /// Sets animations and plays audio accordingly.
    /// </summary>
    void FixedUpdate()
    {
        if(lastGoToEnd != goToEnd)
        {
            lastDistance = 999;
        }
        if(goToEnd)
        {
            anim.SetBool("Roll_Anim", false);
            if(Vector3.Distance(rb.position,target) < lastDistance)
            {
                targetRot = forwardRot;
                Vector3 dir = (target - origin).normalized;
                lastDistance = Vector3.Distance(rb.position,target);
                rb.MovePosition(rb.position + dir * forwardSpeed);
                anim.SetBool("Walk_Anim", true);
                Thump();
            }
            else if(Vector3.Distance(rb.position,target) > 1)
            {
                targetRot = backRot;
                lastDistance = Vector3.Distance(rb.position,target);
                rb.MovePosition(target);
                anim.SetBool("Walk_Anim", false);
            }
            else
            {
                targetRot = backRot;
                anim.SetBool("Walk_Anim", false);
            }
        }
        else
        {
            anim.SetBool("Walk_Anim", false);
            if(Vector3.Distance(rb.position,origin) < lastDistance)
            {
                targetRot = backRot;
                Vector3 dir = (origin - target).normalized;
                lastDistance = Vector3.Distance(rb.position,origin);
                rb.MovePosition(rb.position + dir * backSpeed);
                anim.SetBool("Roll_Anim", true);
                Thump();
            }
            else if(Vector3.Distance(rb.position,origin) > 1)
            {
                targetRot = forwardRot;
                lastDistance = Vector3.Distance(rb.position,origin);
                rb.MovePosition(origin);
                anim.SetBool("Roll_Anim", false);
            }
            else
            {
                targetRot = forwardRot;
                anim.SetBool("Roll_Anim", false);
            }
            
        }

        Quaternion newRot = Quaternion.Slerp(rb.rotation, Quaternion.Euler(0,targetRot,0).normalized, 5 * Time.fixedDeltaTime);

        rb.MoveRotation(newRot);

        lastGoToEnd = goToEnd;
    }

    /// <summary>
    /// Plays the walking noise if possible.
    /// </summary>
    void Thump()
    {
        if(canThump)
        {
            a.pitch = Random.Range(0.5f,1.5f);
            a.Play();
            canThump = false;
            StartCoroutine(ThumpCooldown());
        }
    }

    /// <summary>
    /// Cooldown for the thumping noise.
    /// </summary>
    IEnumerator ThumpCooldown()
    {
        yield return new WaitForSeconds(0.5f);
        canThump = true;
    }
}
