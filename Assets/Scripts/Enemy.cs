using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
	[SerializeField] private float moveSpeed = 1.0f;
	[SerializeField] private Transform[] startPositions;
	[SerializeField] private Transform[] endPositions;

	private int _currentPositionIndex;
	private bool _isMoving;
	private SkinnedMeshRenderer _skinnedMeshRenderer;
	private Animator _animator;
	
	public static Enemy Instance { get; private set; }

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
		else
		{
			Destroy(gameObject);
		}
		
		_skinnedMeshRenderer = GetComponentInChildren<SkinnedMeshRenderer>();
		_skinnedMeshRenderer.enabled = false;
		
		transform.position = startPositions[0].position;
		
		_animator = GetComponent<Animator>();
	}

	private void Update()
	{
		if (_isMoving)
		{
			transform.position = Vector3.MoveTowards(transform.position, endPositions[_currentPositionIndex].position, moveSpeed * Time.deltaTime);
		}
		
		if (Vector3.Distance(endPositions[_currentPositionIndex].position, transform.position) < 0.5f)
		{
			StopMoving();
		}
	}

	public void StartMoving()
	{
		if (_isMoving)
		{
			return;
		}

		_skinnedMeshRenderer.enabled = true;
		_isMoving = true;
		
		transform.rotation = Quaternion.LookRotation(endPositions[_currentPositionIndex].position - transform.position);
	}
	
	private void StopMoving()
	{
		_skinnedMeshRenderer.enabled = false;
		_isMoving = false;
		
		if (_currentPositionIndex + 1 < endPositions.Length)
		{
			_currentPositionIndex++;
			transform.position = startPositions[_currentPositionIndex].position;
		}
		else
		{
			gameObject.SetActive(false);	// Disable the enemy when it reaches its final position
		}
	}
}
