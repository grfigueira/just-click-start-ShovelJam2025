using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChaseGenerator : MonoBehaviour
{
    [SerializeField] private bool debug;
    [SerializeField] private bool initialGeneration;


    [SerializeField] private List<GameObject> chunkPrefabs;
    [SerializeField] private GameObject startTarget;
    [SerializeField] private float moveSpeed;

    private ChaseChunk lastChunk;
    private bool isGenerating;

    private int counter;
    private ChaseChunk nextChunk;

    public void StartGeneration() {
        isGenerating = true;
        nextChunk = chunkPrefabs[0].GetComponent<ChaseChunk>();



        if(initialGeneration) {
            GenerateChunk();
            float moved = lastChunk.GetSize();
            lastChunk.transform.Translate(new Vector2(-moved, 0f));
            lastChunk.distanceMoved = moved;

            nextChunk = chunkPrefabs[0].GetComponent<ChaseChunk>();
            GenerateChunk();
            moved += lastChunk.GetSize();
            lastChunk.transform.Translate(new Vector2(-moved, 0f));
            lastChunk.distanceMoved = moved;

            nextChunk = chunkPrefabs[0].GetComponent<ChaseChunk>();
            GenerateChunk();
            moved += lastChunk.GetSize();
            lastChunk.transform.Translate(new Vector2(-moved, 0f));
            lastChunk.distanceMoved = moved;

            nextChunk = chunkPrefabs[0].GetComponent<ChaseChunk>();
            GenerateChunk();
            moved += lastChunk.GetSize();
            lastChunk.transform.Translate(new Vector2(-moved, 0f));
            lastChunk.distanceMoved = moved;

            nextChunk = chunkPrefabs[0].GetComponent<ChaseChunk>();
            GenerateChunk();
            moved += lastChunk.GetSize();
            lastChunk.transform.Translate(new Vector2(-moved, 0f));
            lastChunk.distanceMoved = moved;
        }
    }

    public void Clear() {
        foreach(ChaseChunk chunk in gameObject.GetComponentsInChildren<ChaseChunk>()) {
            Destroy(chunk.gameObject);
        }
        isGenerating = false;
    }

    private void Update() {
        if(debug)
            foreach(ChaseChunk chunk in transform.GetComponentsInChildren<ChaseChunk>())
                chunk.SetSpeed(moveSpeed);

        if(!isGenerating)
            return;

        GenerateChunk();
    }

    public void CompleteObjective() {
        isGenerating = false;
        ToggleAllMovement();
    }

    private void GenerateChunk() {
        if(lastChunk == null || lastChunk.GetDistanceMoved() + Time.deltaTime * moveSpeed * 2f >= lastChunk.GetSize()/2f + nextChunk.GetSize()/2f) {
            GameObject newChunkObj = Instantiate(nextChunk.gameObject, transform);
            nextChunk = chunkPrefabs[UnityEngine.Random.Range(0, chunkPrefabs.Count)].GetComponent<ChaseChunk>(); ;

            newChunkObj.transform.position = startTarget.transform.position;

            ChaseChunk chunk = newChunkObj.GetComponent<ChaseChunk>();
            chunk.SetSpeed(moveSpeed);

            lastChunk = chunk;

            lastChunk.name = lastChunk.name + "_" + counter;
            counter++;

        }
    }

    public void ToggleAllMovement() {
        foreach(ChaseChunk chunk in gameObject.GetComponentsInChildren<ChaseChunk>()) {
            chunk.ToggleMovement();
        }
    }

    public void StopGeneration() {
        isGenerating = false;
    }

    public bool IsGenerating() { return isGenerating; }

}
