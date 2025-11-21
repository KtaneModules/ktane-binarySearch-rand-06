using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KModkit;
using Random = UnityEngine.Random;

public class binarySearchScript : MonoBehaviour {

	public TextMesh leftNumber, rightNumber; // для текста
	public KMSelectable left, right, submit; // для кнопок
	public GameObject mark; // для обычных объектов
	
	public KMBombModule module; // для выдачи страйков/решения
	public KMSelectable moduleSelectable;
	public KMAudio audio; // обработчик аудио
	public AudioClip buttonSound; // звуки
	
	
	public bool ModuleSolved = false;
	private int N = 25;
	private int goal, current;
	private bool isSelected = false;

	void moveMark(int value)
	{
		float amplitude = 0.065f;
		float step = 2 * amplitude / 99f;
		mark.transform.localPosition = new Vector3(
			-amplitude + step * value,
			mark.transform.localPosition.y,
			mark.transform.localPosition.z
		);
	}
	
	void arrowPress(int direction) // -1 - влево, +1 - вправо
	{
		if (ModuleSolved) return;
		current += N*direction;
		if (current < 0) current = 0;
		if (current > 99) current = 99;
		N = (int)Math.Ceiling(N / 2f);
		rightNumber.text = current.ToString();
		moveMark(current);
		audio.HandlePlaySoundAtTransform(buttonSound.name, transform);
	}
	
	void Start ()
	{
		left.OnInteract += delegate
		{
			arrowPress(-1);
			return false;
		};
		right.OnInteract += delegate
		{
			arrowPress(+1);
			return false;
		};
		submit.OnInteract += delegate
		{
			if (ModuleSolved) return false;
			if (goal == current)
			{
				module.HandlePass();
				ModuleSolved = true;
			}
			else
			{
				module.HandleStrike();
				goal = Random.Range(0, 100);
				current = 50;
				moveMark(current);
				leftNumber.text = goal.ToString();
				rightNumber.text = current.ToString();
				N = 25;
			}
			return false;
		};
		moduleSelectable.OnFocus += delegate { isSelected = true; };
		moduleSelectable.OnDefocus += delegate { isSelected = false; };
		goal = Random.Range(0, 100);
		current = 50;
		moveMark(current);
		leftNumber.text = goal.ToString();
		rightNumber.text = current.ToString();
	}
	
	void Update () {
		if (ModuleSolved || !isSelected) return;
		if (Input.GetKeyDown(KeyCode.LeftArrow))
		{
			left.OnInteract();
		}
		if (Input.GetKeyDown(KeyCode.RightArrow))
		{
			right.OnInteract();
		}

		if (Input.GetKeyDown(KeyCode.Return))
		{
			submit.OnInteract();
		}
	}
	
#pragma warning disable 414
	private readonly string TwitchHelpMessage = "Use !{0} left to press left button. Use !{0} right to press right button. Use !{0} submit to press center button.";
#pragma warning restore 414

	public IEnumerator ProcessTwitchCommand (string Command) {
		yield return null;
		string[] parameters = Command.ToUpper().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string parameter in parameters)
		{
			yield return new WaitForSeconds(0.25f);
			switch (parameter)
			{
				case "LEFT":
				{
					left.OnInteract();
					break;
				}
				case "RIGHT":
				{
					right.OnInteract();
					break;
				}
				case "SUBMIT":
				{
					submit.OnInteract();
					yield break;
				}
				default:
				{
					yield return "sendtochaterror Invalid command.";
					yield break;
				}
			}
		}
	}

	public IEnumerator TwitchHandleForcedSolve() {
		yield return null;
		while (goal != current)
		{
			if (current < goal) right.OnInteract();
			else left.OnInteract();
			yield return new WaitForSeconds(0.25f);
		}
		submit.OnInteract();
	}
}
