using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserParticle : MonoBehaviour
{
    public float damage = 20f;
    public float speed = 15f;
    public string damageTeam = "Player";

    private ParticleSystem particleSystemComponent;
    private Vector2 direction;
    private float timer = 0f;
    private float lifetime = 2f;

    void Start()
    {
        particleSystemComponent = GetComponent<ParticleSystem>();

        
        var main = particleSystemComponent.main;
        main.startSpeed = speed;

        
        particleSystemComponent.Play();
    }

    
    void Update()
    {
        
        transform.position += (Vector3)direction * speed * Time.deltaTime;

        timer += Time.deltaTime;
        if (timer >= lifetime)
            Destroy(gameObject);
    }

    void OnParticleCollision(GameObject other)
    {
        
        Destructible target = other.GetComponent<Destructible>();
        if (target != null && other.CompareTag("Player"))
        {
            target.TakeDamage((int)damage, gameObject);
        }
    }
    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
        transform.right = direction;
    }
}
