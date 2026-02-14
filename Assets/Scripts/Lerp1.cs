// UMD IMDM290 
// Instructor: Myungin Lee
// [a <-----------> b]
// Lerp : Linearly interpolates between two points. 
// https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Vector3.Lerp.html

using UnityEngine;

public class Lerp1 : MonoBehaviour
{
    GameObject[] spheres;
    static int numSphere = 200; 
    float time = 0f;
    bool pulse1 = true, pulse2 = false, pause = false;
    //, pulse2 = false, pause1 = false, pause2 = false;
    Vector3[] startHeart, smallBeat, largeBeat;

    // Start is called before the first frame update
    void Start()
    {
        // Assign proper types and sizes to the variables.
        spheres = new GameObject[numSphere];
        startHeart = new Vector3[numSphere]; 
        smallBeat = new Vector3[numSphere]; 
        largeBeat = new Vector3[numSphere];
        
        // Define target positions. Start = random, End = heart 
        for (int i =0; i < numSphere; i++){      
            float r = 4f; // radius of the circle
            // Circular end position
            float sin = Mathf.Sin(i * 2 * Mathf.PI / numSphere);
            float cos = Mathf.Cos(i * 2 * Mathf.PI / numSphere);
            startHeart[i] = new Vector3(
                            r * Mathf.Sqrt(2f) * sin * sin * sin,
                            r * (-1 * cos * cos * cos -cos * cos + 2 * cos) + 2f,
                            10f);

            r = 5f;
            smallBeat[i] = new Vector3(
                            (r * Mathf.Sqrt(2f) * sin * sin * sin),
                            (r * (-1 * cos * cos * cos -cos * cos + 2 * cos)) + 2f,
                            10f);

            r = 6f;
            largeBeat[i] = new Vector3(
                            (r * Mathf.Sqrt(2f) * sin * sin * sin) + Random.Range(-.7f, .7f),
                            (r * (-1 * cos * cos * cos -cos * cos + 2 * cos)) + Random.Range(-.7f, .7f) + 2f ,
                            10f + Random.Range(-.7f, .7f));
        }
        // Let there be spheres..
        for (int i =0; i < numSphere; i++){
            // Draw primitive elements:
            // https://docs.unity3d.com/6000.0/Documentation/ScriptReference/GameObject.CreatePrimitive.html
            spheres[i] = GameObject.CreatePrimitive(PrimitiveType.Sphere); 

            // Position
            spheres[i].transform.position = startHeart[i];

            // Color. Get the renderer of the spheres and assign colors.
            Renderer sphereRenderer = spheres[i].GetComponent<Renderer>();
            Color color = Color.HSVToRGB(1, 1, 1); // Full saturation and brightness
            sphereRenderer.material.color = color;
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Measure Time 
        time += Time.deltaTime; // Time.deltaTime = The interval in seconds from the last frame to the current one
        // what to update over time?
            // Lerp : Linearly interpolates between two points.
            // https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Vector3.Lerp.html
            // Vector3.Lerp(startPosition, endPosition, lerpFraction)
            
            // lerpFraction variable defines the point between startPosition and endPosition (0~1)
            // let it oscillate over time using sin function
            if (pulse1)
            {
                time += Time.deltaTime;

                float x = time / .4f;
                x = Mathf.Clamp01(x);

                float pulse = Mathf.Sin(x * Mathf.PI);

                for (int i = 0; i < numSphere; i++)
                {
                    spheres[i].transform.position = Vector3.Lerp(startHeart[i], smallBeat[i], pulse);
                }

                if (time >= .4f)
                {
                    pulse1 = false;
                    pulse2 = true;
                    time = 0f;
                }
            }

            if (pulse2)
            {
                time += Time.deltaTime;

                float x = time / 1.2f;
                x = Mathf.Clamp01(x);

                float pulse = Mathf.Sin(x * Mathf.PI);

                for (int i = 0; i < numSphere; i++)
                {
                    spheres[i].transform.position = Vector3.Lerp(startHeart[i], largeBeat[i], pulse);
                    Renderer sphereRenderer = spheres[i].GetComponent<Renderer>();
                    float satVal = Vector3.Distance(
                        spheres[i].transform.position,
                        startHeart[i]
                        );
                    Color color = Color.HSVToRGB(1 - satVal/15f, 1, 1);
                    sphereRenderer.material.color = color;

                }

                if (time >= 1.2f)
                {
                    pulse2 = false;
                    pause = true;
                    time = 0f;

                    for(int i = 0; i < numSphere; i++)
                    {
                        largeBeat[i] = new Vector3(largeBeat[i].x + Random.Range(-.2f, .2f), 
                                                largeBeat[i].y + Random.Range(-.2f, .2f),
                                                largeBeat[i].z + Random.Range(-.2f, .2f));
                        spheres[i].transform.localScale = new Vector3(Random.Range(.7f, 1.5f), 
                                                Random.Range(.7f, 1.5f),
                                                Random.Range(.7f, 1.5f));
                        Renderer sphereRenderer = spheres[i].GetComponent<Renderer>();
                        Color color = Color.HSVToRGB(1, 1, 1);
                        sphereRenderer.material.color = color;
                    }
                }
            }

            if(pause)
            {
                time += Time.deltaTime;
                 
                if(time > 0.7)
                {
                    pulse1 = true;
                    pause = false;
                    time = 0f;
                }
            }


            // Lerp logic. Update position

            // For now, start positions and end positions are fixed. But what if you change it over time?
            // startPosition[i]; endPosition[i];

            // Color Update over time
    }
}
