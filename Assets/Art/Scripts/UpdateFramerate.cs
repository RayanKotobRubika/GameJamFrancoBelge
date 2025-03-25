using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using UnityEditor;
using UnityEngine;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;
using TMPro;

public class UpdateFramerate : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [Range(1, 60)] public int _shaderFramerate = 12;
    [Range(1, 60)] public int _animFramerate = 12;
    [SerializeField] List<Material> shaderMats = new List<Material>();


    private float _para;
    private float _clipLength;

    int seedCount = 0;
    float step;
    float timeCntAnim;
    float timeCntShader;
    float timeCntPerma;

    private void Start()
    {
        step = 1 / _shaderFramerate;
        //print(step);

        if (_animator != null)
            StartCoroutine(SetupAnim());
    }

    private void Update()
    {
        timeCntAnim += Time.deltaTime;
        timeCntShader += Time.deltaTime;
        timeCntPerma += Time.deltaTime;

        if (_animator != null)
        {
            Anim();
        }

        if (shaderMats.Count > 0)
        {
            Shader();
        }
    }

    public IEnumerator SetupAnim()
    {
        _para = 0;
        _animator.speed = 1;

        yield return new WaitForEndOfFrame();

        _clipLength = _animator.GetCurrentAnimatorStateInfo(0).length;
        var state = _animator.GetCurrentAnimatorStateInfo(0);

        //print(state.length);
        _animator.speed = 0;
    }

    public void Anim()
    {
        float timeToPass = 1f / _animFramerate;

        if (_clipLength <= 0 || _clipLength > 60)
        {
            //Debug.Log("! ! ! " + _clipLength);
            _clipLength = 1f;
        }

        if (timeCntAnim >= timeToPass)
        {
            float timeMultiplier = 1f / _clipLength;
            _para += timeToPass * timeMultiplier;

            if (_para > 1)
            {
                _para = Math.Abs(1 - _para);
            }

            _animator.SetFloat("PARA", _para);

            timeCntAnim = 0;
        }
    }

    private void Shader()
    {
        float timeToPass = 1f / _shaderFramerate;

        if (timeCntShader >= timeToPass)
        {
            step = 1 / _shaderFramerate;
            seedCount++;
            //print(step);
            //print(seedCount);

            for (int i = 0; i < shaderMats.Count; i++)
            {
                shaderMats[i].SetInt("_Seed", seedCount);
                shaderMats[i].SetFloat("_TimeCnt", timeCntPerma);
            }

            timeCntShader = 0;
        }
    }


}
