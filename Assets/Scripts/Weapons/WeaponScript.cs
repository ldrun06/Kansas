using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponScript
{
    public enum ProjectileType {
        Bullet = 1,
        Shot = 2,
        Smoking = 3,
        NotApplicable = 4
    }
    private ProjectileType _projectileType;
    private string _name;

    /// <summary>
    /// The weapon is only visible when the player is holding down the 'fire' key.
    /// </summary>
    private bool _isVisWhenFiring;
    private int _firingInterval;
    private AudioClip _fireClip;

    /// <summary>
    /// The designation of the weapon. This word is used whenever an example of this weapon is referenced.
    /// </summary>
    public string Name { get => _name; set => _name = value; }
    public bool OnlyVisWhenFiring { get => _isVisWhenFiring; set => _isVisWhenFiring = value; }
    public int FiringInterval { get => _firingInterval; set => _firingInterval = value; }
    public ProjectileType Projectile_Type { get => _projectileType; set => _projectileType = value; }
    public AudioClip FireClip { get => _fireClip; set => _fireClip = value; }

    public WeaponScript(string name, bool visOnlyWhenFir, ProjectileType type, int firingInterval, AudioClip fireClip) {
        _name = name;
        _isVisWhenFiring = visOnlyWhenFir;
        _firingInterval = firingInterval;
        _projectileType = type;
        _fireClip = fireClip;
        // specify its projectile type
        // specify which particle simulation it needs (fire, smoke, ejected casings)
    }
}
