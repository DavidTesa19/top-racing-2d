using System.Collections;

using System.Collections.Generic;

using UnityEngine;

using System.Linq;



#if UNITY_EDITOR

using UnityEditor;

#endif



public class DrawPathNodes : MonoBehaviour

{

    public Transform transformRootObject;



    WaypointsNode[] waypointNodes;



    // Start is called before the first frame update

    void Start()

    {

 

    }



    void OnDrawGizmos()

    {

        Gizmos.color = Color.blue;



        if (transformRootObject == null)

            return;



        //Get all Waypoints

        waypointNodes = transformRootObject.GetComponentsInChildren<WaypointsNode>();



        //Iterate the list

        foreach (WaypointsNode waypoint in waypointNodes)

        {

       

            foreach (WaypointsNode nextWayPoint in waypoint.nextWaypointNode)

            {

                if (nextWayPoint != null)

                    Gizmos.DrawLine(waypoint.transform.position, nextWayPoint.transform.position);



            }



        }

    }



}