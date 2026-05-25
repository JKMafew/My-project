using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 120f;
    [SerializeField] private int life = 5;

    private InputAction moveAction;
    private InputAction rotateAction;

    [SerializeField] private Transform Cannon;
    [SerializeField] private Bullet bullet;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private float shootCooldown;


    private bool canShoot = true;


    private void Awake()
    {
        // Movimento frente/trás (setas ↑ ↓)
        moveAction = new InputAction(
            name: "Move",
            type: InputActionType.Value,
            binding: "<Keyboard>/upArrow"
        );

        moveAction.AddCompositeBinding("1DAxis")
            .With("Positive", "<Keyboard>/upArrow")
            .With("Negative", "<Keyboard>/downArrow");

        // Rotação esquerda/direita (setas ← →)
        rotateAction = new InputAction(
            name: "Rotate",
            type: InputActionType.Value
        );

        rotateAction.AddCompositeBinding("1DAxis")
            .With("Positive", "<Keyboard>/rightArrow")
            .With("Negative", "<Keyboard>/leftArrow");
    }

    private void OnEnable()
    {
        moveAction.Enable();
        rotateAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        rotateAction.Disable();
    }

    private void Update()
    {
        float moveValue = moveAction.ReadValue<float>();
        float rotateValue = rotateAction.ReadValue<float>();

        // Movimento frente/trás
        transform.Translate(Vector3.forward * moveValue * moveSpeed * Time.deltaTime);

        // Rotação
        transform.Rotate(Vector3.up * rotateValue * rotationSpeed * Time.deltaTime);
    }

    public void GetDamage(int damage)
    {
        life -= damage;
        if (life == 0 )
        {
            string nome = (SceneManager.GetActiveScene().ToString());
            SceneManager.LoadScene("SampleScene");
        }
    }

    public void Shoot(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
        if (!canShoot) return;
        GameObject bala = Instantiate(bullet, Cannon.position, Cannon.rotation).gameObject;
        bala.GetComponent<Rigidbody>().linearVelocity = bala.transform.forward * bulletSpeed;
        canShoot = false;
        StartCoroutine(CanShoot());
        }
    }
    private IEnumerator CanShoot()
    {
        yield return new WaitForSeconds(shootCooldown);
        canShoot = true;

    }
}
