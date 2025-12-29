using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleSaveReset : MonoBehaviour
{
    [Header("Горячие клавиши")]
    public KeyCode resetKey = KeyCode.F12;
    public KeyCode saveKey = KeyCode.F5;
    public KeyCode loadKey = KeyCode.F9;

    [Header("Сообщения")]
    public bool showMessages = true;

    void Update()
    {
        // F12 - Сброс всех сохранений
        if (Input.GetKeyDown(resetKey))
        {
            ResetSaves();
        }

        // F5 - Быстрое сохранение позиции
        if (Input.GetKeyDown(saveKey))
        {
            QuickSavePosition();
        }

        // F9 - Быстрая загрузка позиции
        if (Input.GetKeyDown(loadKey))
        {
            QuickLoadPosition();
        }
    }

    void ResetSaves()
    {
        // 1. Очищаем PlayerPrefs
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        // 2. Удаляем файл сохранения (если используете бинарное)
        string filePath = Application.persistentDataPath + "/save.dat";
        if (System.IO.File.Exists(filePath))
        {
            System.IO.File.Delete(filePath);
        }

        // 3. Сообщение
        if (showMessages)
        {
            Debug.Log(" ВСЕ СОХРАНЕНИЯ УДАЛЕНЫ!");
            Debug.Log("Игра будет начинаться с начала");
        }

        // 4. Можно добавить визуальный эффект
        // StartCoroutine(ShowResetEffect());
    }

    void QuickSavePosition()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Vector3 pos = player.transform.position;

            // Сохраняем в PlayerPrefs
            PlayerPrefs.SetFloat("Quick_X", pos.x);
            PlayerPrefs.SetFloat("Quick_Y", pos.y);
            PlayerPrefs.SetFloat("Quick_Z", pos.z);
            PlayerPrefs.Save();

            if (showMessages)
                Debug.Log($" Быстрое сохранение: {pos}");
        }
    }

    void QuickLoadPosition()
    {
        if (PlayerPrefs.HasKey("Quick_X"))
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                Vector3 pos = new Vector3(
                    PlayerPrefs.GetFloat("Quick_X"),
                    PlayerPrefs.GetFloat("Quick_Y"),
                    PlayerPrefs.GetFloat("Quick_Z")
                );

                player.transform.position = pos;

                if (showMessages)
                    Debug.Log($" Быстрая загрузка: {pos}");
            }
        }
        else if (showMessages)
        {
            Debug.Log("Нет быстрого сохранения");
        }
    }

    // Для кнопки в UI (если нужно)
    public void ResetSavesButton()
    {
        ResetSaves();
    }
}
