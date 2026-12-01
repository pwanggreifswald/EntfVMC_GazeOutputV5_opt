using UnityEngine;
using System.Collections.Generic;
//using UnityEngine.UI;
using TMPro; // match TextMeshPro component
using System.IO;
using System;
using System.IO.Ports;
using System.Threading;
using System.Diagnostics;


public class Manager01 : MonoBehaviour //Manager01
{

    /*  pages design                               prePage/ postPage
    0        Input                                      0    1                  
    1        willkommen                                 0    2
    2        einleitung                                 1    3
    3        demo only hand                             2    4               
    4        demo hand with dot                         3    5
    5        demo hand with dot                         4    6
    6        demo hand with dot                         5    7
    7        demo hand with dot                         6    8
    8         Los gehts                                 7    9
    9         cross with scroll and hints  (runStart)   9    10
    10         cross only     (experimentStart)         9    10
    11        condition1                                9    9
    12        condition2                                9    9
    13        condition3                                9    9
    14        condition4                                9    9
    15       Summerize/pause                           15    16
    16         end                                     15    16      
    */

    //============================================  pages ================================================================
    // define page class
    [System.Serializable]
    public class PageData
    {
        // setup the page links
        [HideInInspector] public int currentPageIndex = 0;
        [HideInInspector] public int prePageIndex = 0;
        [HideInInspector] public int postPageIndex = 0;

        // setup the duration for page loop
        [HideInInspector] public float pageDuration = 0f;

        // setup the objects in page
        public List<GameObject> objectsOnPage = new List<GameObject>();

    }

    // ============================================initilize page parameters ============================================
    // total number of pages
    public PageData[] pages = new PageData[17];                                                                                                  //<---------------------amount of all pages
    // setup pages that will be controlled by timer function (auto run with given time duration )
    private List<int> page4Loop = new List<int> { 9, 10, 11, 12, 13, 14 };                                                                         //<---------------------pages in loop
    // setup different time lengths for pages (for button controled page: -1f, for timer controlled pages: xf in [s] )
    private List<float> pageDurations = new List<float> { -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, 3f, 1f, 37.01f, 61.01f, 37.01f, 61.01f, -1f, -1f };  //3f, 1f, 37.01f, 61.01f, 37.01f, 61.01f,  // 3.01f,       //<---------------------duration for every pages
    // setup different links for pages 
    private List<int> pageLinksPost = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 10, 9, 9, 9, 9, 16, 16 };                                           //<---------------------next page link
    private List<int> pageLinksPre = new List<int> { 0, 0, 1, 2, 3, 4, 5, 6, 7, 9, 9, 9, 9, 9, 9, 15, 15 };                                           //<---------------------last page link


    /* setup pages that for experimental randomized conditions (copy the prepared randomized condition order here,
    e.g. 6,7,8,9 are the page numbers for four different pages) */
    // list 1-3 lines
    private Dictionary<int, List<int>> page4randDict = new Dictionary<int, List<int>>                                                                   //<---------------------  put random list here
    {
        //{0, new List<int> {11,12,13,14}},
        //{1, new List<int> {11,12,13,14}},
        //{2, new List<int> {11,12,13,14}},

        // p03a
        //{0, new List<int> {12,11,12,13,11,12,14,11,14,13,14,13}},
        //{1, new List<int> {13,12,11,13,14,13,11,12,11,14,12,14}},
        //{2, new List<int> {13,14,13,14,11,13,11,12,14,12,11,12}}  

        // p05a
        //{0, new List<int> {13,14,13,14,11,12,14,11,12,13,11,12}},
        //{1, new List<int> {14,13,11,13,12,11,12,14,11,12,13,14}},
        //{2, new List<int> {13,12,11,13,14,12,11,14,13,14,12,11}}  

        // p04a
        //{0, new List<int> {14,12,11,13,11,12,14,13,14,13,11,12}},
        //{1, new List<int> {12,11,14,12,11,13,14,12,13,11,14,13}},
        //{2, new List<int> {14,13,12,13,14,11,14,11,12,13,12,11}}

        // p17a
        //{0, new List<int> {14,13,14,13,12,13,11,14,12,11,12,11}},
        //{1, new List<int> {13,12,11,13,14,12,11,14,12,14,11,13}},
        //{2, new List<int> {13,12,11,12,13,14,12,14,11,14,11,13}}  

        // p07a
        //{0, new List<int> {11,12,11,12,14,12,13,14,13,11,13,14}},
        //{1, new List<int> {11,12,14,13,12,14,13,11,13,14,12,11}},
        //{2, new List<int> {12,11,13,11,13,14,13,12,14,11,12,14}} 

        // p08a
        //{0, new List<int> {14,11,13,11,13,12,14,13,12,11,12,14}},
        //{1, new List<int> {14,11,14,13,12,14,12,11,12,13,11,13}},
        //{2, new List<int> {12,13,14,11,14,11,13,12,11,12,14,13}}

        // p13a
        //{0, new List<int> {12,13,12,14,13,12,13,11,14,11,14,11}},
        //{1, new List<int> {12,14,12,11,13,14,11,14,12,13,11,13}},
        //{2, new List<int> {12,11,12,11,14,13,14,13,11,12,14,13}}

        // p10a
        //{0, new List<int> {14,13,14,12,11,12,11,13,11,12,14,13}},
        //{1, new List<int> {14,13,14,13,11,12,14,11,13,12,11,12}},
        //{2, new List<int> {11,14,13,14,12,11,14,13,12,11,12,13}}

        // p11a
        //{0, new List<int> {11,13,14,13,11,12,14,11,12,14,12,13}},
        //{1, new List<int> {13,14,12,14,13,14,11,12,11,13,12,11}},
        //{2, new List<int> {11,12,13,14,11,12,14,11,13,12,13,14}}

        // p09a
        //{0, new List<int> {12,14,11,12,13,11,13,12,14,13,14,11}},
        //{1, new List<int> {14,11,13,12,11,13,12,11,12,14,13,14}},
        //{2, new List<int> {13,12,14,12,11,13,14,11,12,13,11,14}}

        // p12a
        //{0, new List<int> {12,13,12,11,14,11,14,13,14,12,11,13}},
        //{1, new List<int> {11,12,11,12,11,14,13,12,14,13,14,13}},
        //{2, new List<int> {14,11,12,13,12,11,14,13,11,14,12,13}}

        // p16a
        //{0, new List<int> {14,11,13,14,11,12,13,14,13,12,11,12}},
        //{1, new List<int> {13,11,12,11,14,13,14,13,14,12,11,12}},
        //{2, new List<int> {13,12,13,14,11,12,14,11,12,14,11,13}}

        // p18a
        //{0, new List<int> {13,11,14,11,14,11,13,12,14,12,13,12}},
        //{1, new List<int> {11,13,14,12,13,14,12,13,11,12,14,11}},
        //{2, new List<int> {12,14,12,11,13,14,12,14,13,11,13,11}}

        // p21a
        //{0, new List<int> {13,14,12,11,14,13,11,12,13,14,11,12}},
        //{1, new List<int> {14,12,11,13,11,13,11,13,14,12,14,12}},
        //{2, new List<int> {14,13,11,14,12,13,12,11,12,13,14,11}}

        // p02a
        //{0, new List<int> {11,13,14,12,11,12,14,13,11,12,14,13}},
        //{1, new List<int> {11,14,12,14,13,11,13,11,13,12,14,12}},
        //{2, new List<int> {12,11,13,14,13,11,12,13,14,12,11,14}}

        // p23a
        //{0, new List<int> {12,13,11,14,11,13,11,14,12,13,12,14}},
        //{1, new List<int> {13,12,11,14,12,13,14,11,12,11,14,13}},
        //{2, new List<int> {12,11,14,13,14,11,14,12,13,12,11,13}}

        // p22a
        //{0, new List<int> {12,11,12,13,12,14,13,14,11,14,13,11}},
        //{1, new List<int> {13,11,12,14,11,12,11,13,12,14,13,14}},
        //{2, new List<int> {11,12,14,12,13,14,12,13,11,13,11,14}}

        // p29a
        //{0, new List<int> {11,12,13,12,14,11,12,13,14,11,13,14}},
        //{1, new List<int> {13,12,11,14,11,12,13,12,14,11,13,14}},
        //{2, new List<int> {13,14,13,14,13,12,11,14,12,11,12,11}}

        // p14a
        //{0, new List<int> {13,14,11,14,12,13,14,12,11,12,13,11}},
        //{1, new List<int> {11,12,13,14,11,14,13,12,13,11,12,14}},
        //{2, new List<int> {11,14,12,11,13,14,12,14,13,12,11,13}}

        // p19a
        //{0, new List<int> {11,12,14,11,13,14,13,11,13,12,14,12}},
        //{1, new List<int> {14,12,11,12,14,13,11,14,13,11,13,12}},
        //{2, new List<int> {12,13,14,13,14,11,12,11,12,11,13,14}}

        // p20a
        //{0, new List<int> {13,12,13,11,14,12,14,11,14,13,11,12}},
        //{1, new List<int> {13,14,13,14,11,12,11,12,14,13,12,11}},
        //{2, new List<int> {14,12,14,13,11,12,11,14,13,12,11,13}}

        // p25a
        //{0, new List<int> {11,14,11,13,12,13,14,13,12,11,14,12}},
        //{1, new List<int> {12,13,14,13,14,11,13,11,12,11,14,12}},
        //{2, new List<int> {14,12,13,14,12,11,13,12,14,11,13,11}}

        // p26a
        //{0, new List<int> {12,13,14,11,14,12,11,12,13,11,13,14}},
        //{1, new List<int> {13,11,13,14,13,14,12,11,12,11,14,12}},
        //{2, new List<int> {11,12,11,13,14,13,12,11,12,14,13,14}}

        // p24a
        //{0, new List<int> {13,14,12,13,11,14,11,13,12,14,11,12}},
        //{1, new List<int> {13,12,11,12,13,14,12,11,14,11,13,14}},
        //{2, new List<int> {12,13,14,11,13,11,13,12,14,11,14,12}}

        // p28a
        //{0, new List<int> {13,12,14,11,12,11,12,13,14,11,14,13}},
        //{1, new List<int> {12,14,13,14,12,11,12,13,11,13,14,11}},
        //{2, new List<int> {12,13,11,12,14,11,14,12,13,14,11,13}}

        // p30a
        //{0, new List<int> {11,12,11,13,14,13,14,11,12,14,12,13}},
        //{1, new List<int> {14,13,14,11,13,14,12,11,12,11,12,13}},
        //{2, new List<int> {12,14,12,11,13,11,14,12,11,13,14,13}}

        // p06a
        //{0, new List<int> {12,14,13,11,14,12,13,14,11,12,11,13}},
        //{1, new List<int> {14,12,14,13,11,12,14,13,12,11,13,11}},
        //{2, new List<int> {14,13,12,13,11,14,13,11,14,12,11,12}}

        // p15a
        //{0, new List<int> {13,12,14,13,11,14,12,13,12,11,14,11}},
        //{1, new List<int> {13,12,14,11,13,11,14,13,12,11,14,12}},
        //{2, new List<int> {12,13,11,12,11,14,12,11,14,13,14,13}}

        // p27a
        //{0, new List<int> {12,13,14,11,14,11,12,13,12,11,14,13}},
        //{1, new List<int> {12,13,11,13,11,14,11,12,13,14,12,14}},
        //{2, new List<int> {13,11,12,11,13,14,13,12,14,11,14,12}}


        // p32a
        //{0, new List<int> {14,12,13,11,12,11,12,14,13,11,13,14}},
        //{1, new List<int> {11,13,12,14,12,14,13,11,14,13,11,12}},
        //{2, new List<int> {12,11,14,12,11,13,14,11,13,12,14,13}}

        // p31a
        //{0, new List<int> {12,13,14,11,12,13,14,11,12,13,14,11}},
        //{1, new List<int> {11,12,14,13,11,13,14,12,14,12,13,11}},
        //{2, new List<int> {14,13,14,12,13,12,11,12,11,13,11,14}}


        /////////////////////////////////////////////////////////////

        //p01b
        //{0, new List<int> {13,12,14,11,12,14,13,14,11,12,11,13}},
        //{1, new List<int> {13,14,11,14,12,14,11,13,12,13,12,11}},
        //{2, new List<int> {13,14,11,12,11,14,12,11,13,12,13,14}},
        //{3, new List<int> {12,13,14,11,14,11,12,14,12,13,11,13}},
        //{4, new List<int> {14,12,13,11,12,13,14,11,13,11,12,14}}

        //p03b
        //{0, new List<int> {12,14,12,11,13,14,11,13,11,13,12,14}},
        //{1, new List<int> {12,11,13,11,13,14,12,14,12,14,11,13}},
        //{2, new List<int> {14,12,14,11,12,11,13,14,13,11,13,12}},
        //{3, new List<int> {12,11,13,14,11,14,12,13,14,12,13,11}},
        //{4, new List<int> {13,14,11,13,11,12,14,13,12,14,11,12}}

        //p04b
        //{0, new List<int> {12,11,14,13,12,13,11,13,14,11,12,14}},
        //{1, new List<int> {12,13,14,11,12,11,13,14,13,14,12,11}},
        //{2, new List<int> {11,13,12,11,13,12,14,12,14,11,14,13}},
        //{3, new List<int> {14,13,12,14,11,13,14,13,12,11,12,11}},
        //{4, new List<int> {12,11,14,11,12,13,14,13,14,12,13,11}}

        //p05b
        //{0, new List<int> {13,14,12,11,13,12,11,13,14,12,11,14}},
        //{1, new List<int> {12,13,14,11,14,13,12,11,14,13,11,12}},
        //{2, new List<int> {14,13,11,12,13,14,13,11,12,11,12,14}},
        //{3, new List<int> {13,11,12,13,12,14,11,13,11,14,12,14}},
        //{4, new List<int> {11,14,12,13,14,13,12,14,12,11,13,11}}

        //p017b
        //{0, new List<int> {12,14,12,11,13,14,12,11,13,14,11,13}},
        //{1, new List<int> {14,12,14,12,13,11,13,11,12,13,14,11}},
        //{2, new List<int> {11,13,12,11,13,11,14,12,14,13,14,12}},
        //{3, new List<int> {13,11,14,12,13,11,14,12,14,13,11,12}},
        //{4, new List<int> {14,11,12,14,11,13,11,13,14,12,13,12}}

        //p07b
        //{0, new List<int> {11,14,12,13,12,13,12,14,13,11,14,11}},
        //{1, new List<int> {13,11,14,11,12,13,11,12,14,12,14,13}},
        //{2, new List<int> {14,11,13,14,12,13,11,12,14,11,13,12}},
        //{3, new List<int> {13,12,11,14,12,13,11,14,13,11,12,14}},
        //{4, new List<int> {12,13,11,12,14,13,14,13,11,14,12,11}}

        //p08b
        //{0, new List<int> {11,12,11,12,11,14,13,12,13,14,13,14}},
        //{1, new List<int> {14,12,11,13,11,13,12,13,14,11,14,12}},
        //{2, new List<int> {11,13,14,11,12,13,12,14,13,12,14,11}},
        //{3, new List<int> {13,11,14,11,14,11,12,14,12,13,12,13}},
        //{4, new List<int> {14,11,13,12,13,14,11,12,14,12,13,11}}

        //p11b
        //{0, new List<int> {11,12,14,13,14,13,11,12,14,11,12,13}},
        //{1, new List<int> {11,14,12,11,12,13,12,14,13,14,13,11}},
        //{2, new List<int> {11,13,11,14,12,11,14,13,12,13,14,12}},
        //{3, new List<int> {14,11,13,12,13,14,12,11,12,13,14,11}},
        //{4, new List<int> {11,14,12,11,13,12,13,14,13,11,12,14}}

        //p10b
        //{0, new List<int> {14,13,11,12,11,14,12,13,11,14,12,13}},
        //{1, new List<int> {11,12,11,13,11,13,14,12,14,13,14,12}},
        //{2, new List<int> {12,14,11,12,13,14,13,14,11,13,11,12}},
        //{3, new List<int> {11,14,12,13,14,11,12,13,12,13,14,11}},
        //{4, new List<int> {13,12,14,13,11,12,11,13,11,14,12,14}}

        //p09b
        //{0, new List<int> {14,12,11,14,13,12,13,11,13,12,11,14}},
        //{1, new List<int> {12,14,12,11,13,11,14,11,12,13,14,13}},
        //{2, new List<int> {11,12,14,12,13,12,14,13,11,13,11,14}},
        //{3, new List<int> {13,14,11,12,13,14,13,11,12,11,14,12}},
        //{4, new List<int> {14,13,12,13,14,11,14,13,12,11,12,11}}

        //p12b
        //{0, new List<int> {14,12,13,11,13,11,12,11,13,14,12,14}},
        //{1, new List<int> {11,12,14,12,11,13,14,13,12,13,11,14}},
        //{2, new List<int> {11,13,14,11,14,12,14,11,12,13,12,13}},
        //{3, new List<int> {14,12,13,12,11,12,11,13,14,11,14,13}},
        //{4, new List<int> {12,13,11,12,14,12,14,11,13,14,11,13}}

        //p21b
        //{0, new List<int> {13,11,12,11,14,11,12,13,14,12,13,14}},
        //{1, new List<int> {14,11,13,14,12,11,13,12,11,13,14,12}},
        //{2, new List<int> {13,11,12,11,14,12,13,14,13,14,12,11}},
        //{3, new List<int> {13,14,11,14,12,13,12,13,11,12,11,14}},
        //{4, new List<int> {11,14,13,12,13,12,13,11,14,12,11,14}}

        //p18b
        //{0, new List<int> {13,11,12,13,11,12,14,13,14,11,14,12}},
        //{1, new List<int> {14,12,11,13,14,11,13,11,13,12,14,12}},
        //{2, new List<int> {13,14,12,14,11,12,13,14,11,13,12,11}},
        //{3, new List<int> {11,14,12,13,14,13,11,13,11,12,14,12}},
        //{4, new List<int> {13,11,12,13,12,11,14,13,12,14,11,14}}

        //p23b
        //{0, new List<int> {12,13,12,14,11,12,11,13,14,11,14,13}},
        //{1, new List<int> {12,14,13,12,11,12,14,13,11,13,11,14}},
        //{2, new List<int> {11,14,11,13,12,11,13,12,14,13,12,14}},
        //{3, new List<int> {13,12,11,12,11,13,14,13,11,14,12,14}},
        //{4, new List<int> {14,12,11,12,13,14,11,13,14,12,11,13}}

        //p22b
        //{0, new List<int> {14,11,12,13,14,12,11,12,11,13,14,13}},
        //{1, new List<int> {11,14,13,12,14,13,11,12,11,14,12,13}},
        //{2, new List<int> {13,12,13,11,14,11,14,11,14,12,13,12}},
        //{3, new List<int> {11,14,11,12,13,11,14,12,14,13,12,13}},
        //{4, new List<int> {12,13,14,11,12,11,13,12,14,13,11,14}}

        //p29b
        //{0, new List<int> {13,12,11,12,13,11,14,11,14,12,13,14}},
        //{1, new List<int> {13,12,14,13,11,14,11,12,14,13,12,11}},
        //{2, new List<int> {12,14,11,13,14,12,13,12,11,13,11,14}},
        //{3, new List<int> {13,14,13,11,12,14,12,13,11,14,11,12}},
        //{4, new List<int> {13,12,14,13,12,11,13,14,11,14,11,12}}

        //p19b
        //{0, new List<int> {11,14,13,14,12,11,13,14,12,11,13,12}},
        //{1, new List<int> {14,13,11,13,12,13,12,11,12,14,11,14}},
        //{2, new List<int> {12,13,11,13,12,14,12,11,14,13,11,14}},
        //{3, new List<int> {13,11,14,12,11,12,14,12,11,13,14,13}},
        //{4, new List<int> {14,12,11,13,12,13,14,11,12,13,14,11}}

        //p14b
        //{0, new List<int> {14,12,13,11,13,11,13,11,12,14,12,14}},
        //{1, new List<int> {14,11,12,11,14,11,13,14,12,13,12,13}},
        //{2, new List<int> {11,12,14,11,14,12,13,12,11,13,14,13}},
        //{3, new List<int> {13,12,11,13,11,14,13,14,12,11,14,12}},
        //{4, new List<int> {11,14,12,14,11,12,13,11,12,13,14,13}}

        //p25b
        //{0, new List<int> {11,14,13,12,11,12,14,12,13,14,13,11}},
        //{1, new List<int> {11,13,11,14,12,13,12,14,13,11,14,12}},
        //{2, new List<int> {12,13,14,11,14,13,11,12,14,13,11,12}},
        //{3, new List<int> {13,11,12,14,12,11,14,13,12,14,13,11}},
        //{4, new List<int> {11,14,12,13,12,11,12,14,13,14,13,11}}

        //p26b
        //{0, new List<int> {13,11,12,14,12,13,12,11,13,14,11,14}},
        //{1, new List<int> {14,13,11,14,12,13,11,12,11,14,13,12}},
        //{2, new List<int> {14,13,11,12,14,11,12,14,11,13,12,13}},
        //{3, new List<int> {14,11,13,12,14,12,11,13,12,13,14,11}},
        //{4, new List<int> {13,14,13,11,12,11,14,12,11,12,14,13}}

        //p24b
        //{0, new List<int> {13,11,12,14,13,11,14,12,14,11,13,12}},
        //{1, new List<int> {13,12,13,12,14,11,14,11,13,14,12,11}},
        //{2, new List<int> {12,14,13,14,13,11,14,12,11,12,11,13}},
        //{3, new List<int> {13,11,14,11,14,11,12,13,12,14,12,13}},
        //{4, new List<int> {11,14,12,14,12,14,13,11,13,12,11,13}}

        //p28b
        //{0, new List<int> {14,11,13,11,12,13,12,14,11,12,13,14}},
        //{1, new List<int> {13,12,14,12,14,12,13,11,14,11,13,11}},
        //{2, new List<int> {12,11,12,14,13,11,13,14,13,11,12,14}},
        //{3, new List<int> {11,12,14,13,14,13,11,13,11,12,14,12}},
        //{4, new List<int> {14,13,12,14,11,14,13,12,11,13,12,11}}

        //p30b
        //{0, new List<int> {12,14,11,12,13,12,14,13,11,13,14,11}},
        //{1, new List<int> {12,14,13,11,14,12,14,13,11,12,11,13}},
        //{2, new List<int> {11,14,13,12,14,12,11,14,13,12,11,13}},
        //{3, new List<int> {13,11,13,12,11,14,11,14,12,14,13,12}},
        //{4, new List<int> {14,11,12,14,11,14,12,13,11,13,12,13}}

        //p15b
        //{0, new List<int> {11,14,12,13,14,13,11,12,11,12,13,14}},
        //{1, new List<int> {12,11,14,12,13,12,11,14,13,14,11,13}},
        //{2, new List<int> {14,12,14,11,13,11,12,11,13,12,13,14}},
        //{3, new List<int> {11,13,14,11,12,11,14,13,12,13,14,12}},
        //{4, new List<int> {11,14,12,13,11,12,11,12,14,13,14,13}}

        //p31b
        //{0, new List<int> {11,12,13,14,11,12,13,12,14,11,13,14}},
        //{1, new List<int> {14,12,13,11,14,11,12,13,11,12,14,13}},
        //{2, new List<int> {11,12,14,13,14,12,13,11,13,14,11,12}},
        //{3, new List<int> {14,13,11,13,11,12,11,12,14,12,13,14}},
        //{4, new List<int> {12,13,11,14,13,12,14,11,12,11,13,14}}


        //p32b
        {0, new List<int> {14,12,13,11,12,14,13,11,13,11,12,14}},
        {1, new List<int> {12,14,11,12,14,13,12,13,14,11,13,11}},
        {2, new List<int> {11,13,14,12,13,11,12,14,13,14,11,12}},
        {3, new List<int> {12,11,12,13,11,12,14,11,14,13,14,13}},
        {4, new List<int> {13,12,11,13,14,13,11,12,11,14,12,14}}


    };
    private List<int> page4rand = new List<int>();



    //============================================  controll flow ===============================================================
    // initialize the parameter for the controll flow.
    // define and initialize the current page number and indexes as well as the last page number
    private int currentPage = 0;
    private int currentConditionIndex = 0;
    private int currentRunIndex = 0;
    private int lastPageIndex = 16;             //<----------------------------Page from 0, lastpage = allpages-1
    private int summaryPageIndex = 15;   // lastPageIndex-1


    // define and initialize timer for the timer function 
    private float pageTimer = 0f;
    // here is the second cross, HERE should l be the page index directly before the experimental conditons in page4Loop page indexes, e.g. here is the (8)
    private int experimentStart = 10;          //<----------------------------Second Cross Page
    private int runStart = 9;                 //<----------------------------First Cross Page
    private List<int> protectedPageForward = new List<int> { 9, 10, 11, 12, 13, 14 }; //  9, 10, 11, 12, 13, 14 //<-------------------pages not allowed to use forward key { 9, 10, 11, 12, 13, 14 }
    private List<int> protectedPageBackward = new List<int> {1, 9, 10, 11, 12, 13, 14, 15, 16}; //<------------------pages not allowed to use backward key {9, 10, 11, 12, 13, 14 }
    // define pages for trigger invisibility
    private List<int> page4invis = new List<int> { 11, 12, 13, 14 };
    public float invisDuration = 1f; // hide hand for X second, and keep ball still for X second 

    // define the start page for the loop (real start of the experiment, randomized trials)
    /*
     0->1->2->3->4->5->6->7

     Willkommen-> Einleitung -> demoHand -> demo 1 ->  demo 2 -> demo 3  -> demo 4 -> cross with Hint (score) -> cross alone -> random experimental conditon [1,2,3,4] -> (show the last score)->  Summerize -> End

        (0)    ->     (1)    ->   (2)    ->  (3)  ->  (4)     ->  (5)    -> (6)    ->        (7)              ->     (8)     ->   page4Loop [(9),(10),(11),(12)]       ->       (7)            ->    (13)    -> 14
                                                                                              |                                     |
                                                                                              |-------------------------------------|
    */


    //============================================  experimental parameters ===========================================================
    // initialize the experiment conditions, match the experimental setup (parameters) with the page index
    // delayframes/60Hz screenrate
    private Dictionary<int, int> delayFramesDict = new Dictionary<int, int>
        {
            {3, 0},                    // {pageIndex, delayFrame (each frame = 0.01s)}

            {4, 30},
            {5, 50},
            {6, 50},
            {7, 83},

            {11, 30},
            {12, 50},
            {13, 50},
            {14, 83}
        };
    // frequency
    private Dictionary<int, float> frequencyDict = new Dictionary<int, float>
        {
            //{3, 0.0f},              // {pageIndex, ball frequency (Hz)}

            {4, 0.5f},
            {5, 0.5f},
            {6, 0.3f},
            {7, 0.3f},

            {9,  0.0f},
            {10, 0.0f},

            {11, 0.5f},
            {12, 0.3f},
            {13, 0.5f},
            {14, 0.3f}
        };
    // condition name
    private Dictionary<int, string> conditionDict = new Dictionary<int, string>
        {
            {11, "Fast Speed/Small Delay"},            // {pageIndex, show condition name}
            {12, "Slow Speed/Small Delay"},
            {13, "Fast Speed/Large Delay"},
            {14, "Slow Speed/Large Delay"},
            {999, "Ein Block geschafft! " }
        };

    private List<int> conditionOrderList;

    [HideInInspector] public float currentBallFrequency = 0.5f; // set ball frequency to default value
    [HideInInspector] public int currentHandDelay = 50; // set hand delay to default value

    //==================================================== for Scores ==============================================================================
    // Reference to score caulator
    public ScoreCaculator2 scoreCaculator2;  // read the list of the frameInfo
    public TextMeshProUGUI Score;
    public TextMeshProUGUI Condition;
    public TextMeshProUGUI Summary;

    public TMP_InputField ExperimentordnerInput;
    public TMP_InputField ParticipantnumberInput;

    private List<string> scoreList = new List<string> { " " }; // first score is 0
    private List<string> scoreList2Summary = new List<string>();
    private int currentScoreIndex = 0;
    private bool start2ReadScore = false;
    private int pageShowScore = 9;                                           //<-----------------------------  
    private string filePath;   //= @"D:\Logs\Dotlog\testSaveScores.csv"        <-----------------------------                                                                             
    private string filePathScore;
    private string fileNameScore;

    //================================= for trigger sender ===========================================================================================

    // set trigger box parameter

    //private bool sendPulse = false;
    //public string comPort = "COM5";
    public bool usingCOM5 = true; 
    private string comPort;                                        //<-------------------------------
    private int baudRate = 2000000;
    private SerialPort TriggerBox;

    // prepare trigger values                                               //<-------------------------------
    private Dictionary<int, byte> triggerSenderDict = new Dictionary<int, byte>
        {
            {0,  0x01},
            {1,  0x02},
            {2,  0x03},
            {3,  0x04},
            {4,  0x05},
            {5,  0x06},
            {6,  0x07},
            {7,  0x08},
            {8,  0x09},
            {9,  0x0A},
            {10, 0x0B},
            {11, 0x0C},
            {12, 0x0D},
            {13, 0x0E},
            {14, 0x0F},
            {15, 0x10},
            {16, 0x11},
            {17, 0x12}
        };

    // Create a class to hold frame information
    public class TriggerInfo
    {
        public int frame;
        public float time;
        public string realWorldTime;
        public int value;    // declear type int, automatically convert hex into int
    }

    private List<TriggerInfo> triggerInfoList = new List<TriggerInfo>();
    private Stopwatch realWorldTimeStopwatch = new Stopwatch();

    private string filePathTrigger;
    private string fileNameTrigger;

    //================================= for debug ===========================================================================================

    //show Pagenumber
    private Dictionary<int, string> pagenumberDict = new Dictionary<int, string>
        {
            {11, "11"},
            {12, "12"},
            {13, "13"},
            {14, "14"},
        };

    // dummy show text for Debug parameters
    public TextMeshProUGUI Fz;
    public TextMeshProUGUI Delay;
    public TextMeshProUGUI Pagenumber;

    // using debugMode
    public bool usingShowScore = true;
    
    public bool usingDebugMode = true;                                        //<-------------------------------------

    private int readScoreCounter = 0; // for debug

    public bool usingTriggerBox = false;



    //================================= start main function ===========================================================================================

    void Start()
    {
        realWorldTimeStopwatch.Start();

        if (usingTriggerBox)
        {
            if (usingCOM5)
            {
                comPort = "COM5"; 
            }
            else
            {
                comPort = "COM3";
            }
            
            UnityEngine.Debug.Log("Triggerbox on port: " + comPort);
            TriggerBox = new SerialPort(comPort, baudRate);
            TriggerBox.ReadTimeout = 5000;
            TriggerBox.Open();
        }


        // initialize the pages
        InitializePages(pageDurations, pageLinksPost, pageLinksPre); // all the game object are activated.
        InitializeRun(0);   //initial first run
        InitializeConditionNames(page4rand);   // add 999 to the end of page4rand and create a new list for conditionOrderList
        //CheckGameObjectAtBeginning();

        UpdateFilePath();

        HideAllObjects();
        ShowPageObjects(0);
    }


    //void FixedUpdate()
    void Update()
    {
        
        if (page4Loop.Contains(currentPage))
        {
            //pageTimer += Time.fixedDeltaTime;
            pageTimer += Time.deltaTime;


            // set invisible for the hand for some time updates
            if (page4invis.Contains(currentPage) & (pageTimer >= invisDuration))
            {

                SetInvisiblePageObjects(currentPage, true);

            }


            if (pageTimer >= pages[currentPage].pageDuration)
            {

                HidePageObjects(currentPage);

                // add the trigger for read score, start read score first passed page 7 
                if (page4rand.Contains(currentPage))
                {
                    start2ReadScore = true;
                }



                currentPage = pages[currentPage].postPageIndex;  // prepare to show new page (update the currentPage index from the previous page )
                pageTimer = 0f;

                if ((currentPage == experimentStart) & (currentConditionIndex < page4rand.Count)) // experimentStart 
                {
                    UpdatePostPageIndex(page4rand[currentConditionIndex]);   /*link next page to the exp condition going to show, REASON: exp always start from 
                                                                              * the second + (cross), so where the page for the second cross is need to check 
                                                                              * and link to the next experimental conditon*/
                    currentConditionIndex++;
                    //ShowPageObjects(currentPage);                  // move show new page here
                }
                else if ((currentPage == experimentStart) & (currentConditionIndex >= page4rand.Count))
                {
                    currentPage = summaryPageIndex; // this the first page after the end loop
                    scoreList2Summary = new List<string>(scoreList);
                    scoreList = new List<string> { " " };
                    if (currentRunIndex < page4randDict.Count - 1)
                    {
                        currentRunIndex++;
                        InitializeRun(currentRunIndex);
                        InitializeConditionNames(page4rand);
                        currentConditionIndex = 0;
                        currentScoreIndex = 0;
                        start2ReadScore = false;
                        UpdatePostPageIndex(runStart);
                    }
                    else
                    {
                        UpdatePostPageIndex(lastPageIndex);
                    }

                }

                ShowPageObjects(currentPage);  // show the new page 

            }
            else
            {
                HandleInput();
            }
        }
        else
        {
            HandleInput();
        }
    }

    void OnApplicationQuit()
    {
        if (usingTriggerBox)
        {
            if (TriggerBox.IsOpen)
            {
                TriggerBox.Close();
            }
        }
    }
    

    //================================= define extral functions ==================================================

    //************* functions for show objects on pages ***************************
    void ShowPageObjects(int pageIndex)
    {
        // send trigger before show object
        if (usingTriggerBox)
        {
            SendTTL(pageIndex);
            SaveTriggerInfo(pageIndex);
            SaveTriggerInfoToCSV();
        }

        /*
        // hide/disable mouse here
        if (pageIndex == 0)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
        */

        //HidePageObjects(pageIndex);
        foreach (GameObject obj in pages[pageIndex].objectsOnPage)
        {
            obj.SetActive(true);
        }

        if (!page4invis.Contains(pageIndex)) // for test invisible
        {
            foreach (GameObject obj in pages[pageIndex].objectsOnPage)
            {

                SetObjectVisibility(obj, true);
            }

        }

        // define here a special show-object-mechanism for showing scores and conditions
        // check page, if on the first cross (score, condition) or trail pages (delay, frequency)
        if (frequencyDict.ContainsKey(pageIndex))
        {
            currentBallFrequency = frequencyDict[pageIndex];
            string text2showFz = "Frequency: " + frequencyDict[pageIndex].ToString() + " Hz";

            if (usingDebugMode)
            {
                showText(Fz, text2showFz);
            }
        }

        if (delayFramesDict.ContainsKey(pageIndex))
        {
            currentHandDelay = delayFramesDict[pageIndex];
            string text2showDelay = "Delay: " + delayFramesDict[pageIndex].ToString() + " Frames";

            if (usingDebugMode)
            {
                showText(Delay, text2showDelay);
            }
        }

        if (pagenumberDict.ContainsKey(pageIndex))
        {
            string text2showPagenumber = " Page: " + pagenumberDict[pageIndex];
            //Debug.Log("RUN");

            if (usingDebugMode)
            {
                showText(Pagenumber, text2showPagenumber);
            }
        }

        if (pageIndex == pageShowScore)  //page to show score == 9
        {
            readScore();
            string text2showCondition = "Condition: " + conditionDict[conditionOrderList[currentConditionIndex]];
            string text2showScore = "Error: " + scoreList[currentScoreIndex];
            currentScoreIndex++;

            if (usingShowScore)
            {
                showText(Score, text2showScore);
            }
            showText(Condition, text2showCondition);
        }

        if (pageIndex == summaryPageIndex)
        {
            string text2showSummary = "Zusammenfassung: " + string.Join(";\n", scoreList2Summary.GetRange(1, scoreList2Summary.Count - 1).ToArray());

            showText(Summary, text2showSummary);
            SaveScoreToCSV();
        }


    }

    // set save file name
    private void UpdateFilePath()
    {
        filePath = ExperimentordnerInput.text;
        fileNameScore = ParticipantnumberInput.text + "_testSaveScores.csv";
        filePathScore = Path.Combine(filePath, fileNameScore);
        fileNameTrigger = ParticipantnumberInput.text + "_trigger.csv";
        filePathTrigger = Path.Combine(filePath, fileNameTrigger);
    }

    void readScore()
    {
        //List<float> copiedscoreList = scoreCaculate.scoreList;
        if (start2ReadScore)
        {
            scoreList.Add(scoreCaculator2.score.ToString("F4"));//"F4"
            // for debug
            UnityEngine.Debug.Log($"Here is the readout score from the control manager: {readScoreCounter}: {scoreCaculator2.score} !");
            readScoreCounter++;
        }
    }

    void showText(TextMeshProUGUI textObject, string textToShow)
    {
        if (textObject != null)
        {
            textObject.text = textToShow;
        }
    }

    void HideAllObjects()
    {
        foreach (PageData page in pages)
        {
            foreach (GameObject obj in page.objectsOnPage)
            {
                obj.SetActive(false);             // deactive object
                SetObjectVisibility(obj, false);  // hide object
            }
        }



    }

    void HidePageObjects(int pageIndex)
    {
        foreach (GameObject obj in pages[pageIndex].objectsOnPage)
        {
            obj.SetActive(false);
            SetObjectVisibility(obj, false);
        }
    }



    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            HidePageObjects(currentPage);
            currentPage = 0;
            pageTimer = 0f;
            currentConditionIndex = 0;
            currentScoreIndex = 0;
            start2ReadScore = false;
            scoreList = new List<string> { " " };
            ShowPageObjects(currentPage);

        }
        else if (Input.GetKeyDown(KeyCode.Keypad6))  //KeyCode.RightArrow
        {
            if (!protectedPageForward.Contains(currentPage))
            {
                HidePageObjects(currentPage);
                // Reset the timer whenever a page is skipped
                pageTimer = 0f;
                
     
                
                if (page4rand.Contains(currentPage))
                {
                    scoreList.Add("skipped");
                }
                currentPage = pages[currentPage].postPageIndex;
                ShowPageObjects(currentPage);
            }
        }
        else if (Input.GetKeyDown(KeyCode.Keypad4))  //KeyCode.LeftArrow
        {
            if (!protectedPageBackward.Contains(currentPage))
            {
                // during the experiment loop , will always back to the beginning of the RUN, need to fix it later, should has no function during the loop
                HidePageObjects(currentPage);
                currentPage = pages[currentPage].prePageIndex;
                pageTimer = 0f;
                currentConditionIndex = 0;
                currentScoreIndex = 0;
                start2ReadScore = false;
                scoreList = new List<string> { " " };   // change it later, if the back is pressed at the very end, the scoreList will be kept
                ShowPageObjects(currentPage);
            }
        }
    }


    void UpdatePostPageIndex(int newPostPageIndex)
    {
        pages[currentPage].postPageIndex = newPostPageIndex;
    }

    void EndScript()
    {
        HideAllObjects();
        // end script
        enabled = false;
    }

    void CheckGameObjectAtBeginning()
    {
        int pageNumberCheckCounter = 0;
        foreach (PageData page in pages)
        {
            int counterActiveObject = 0;
            foreach (GameObject obj in pages[pageNumberCheckCounter].objectsOnPage)
            {
                if (obj.activeSelf)
                {
                    counterActiveObject++;
                }
            }
            UnityEngine.Debug.Log($"On the page: {pageNumberCheckCounter}, there are {page.objectsOnPage.Count} game objects, there are {counterActiveObject} active game objects.");
            pageNumberCheckCounter++;
        }

    }

    public void SaveScoreToCSV()
    {
        UpdateFilePath();

        using (StreamWriter writer = File.AppendText(filePathScore))
        //using (StreamWriter writer = new StreamWriter(filePathScore))
        {
            foreach (string score in scoreList2Summary)
            {
                writer.WriteLine(score);
            }
            // add blank line between different Runs
            writer.WriteLine();
        }
    }

    private void SaveTriggerInfo(int pageIndex)
    {
        // Get the current real-world time and format it
        System.DateTime dateTimeNow = System.DateTime.Now;
        string formattedRealWorldTime = dateTimeNow.ToString("yyyy-MM-dd-HH:mm:ss:fff");

        // Create a new FrameInfo instance and add it to the list
        TriggerInfo triggerInfo = new TriggerInfo
        {
            frame = Time.frameCount,
            time = Time.time,
            realWorldTime = formattedRealWorldTime,
            value = triggerSenderDict[pageIndex]
        };

        triggerInfoList.Add(triggerInfo);

        UnityEngine.Debug.Log("Trigger info saved.");
    }


    private void SaveTriggerInfoToCSV()
    {
        UpdateFilePath();

        // Overwrite the CSV file with new content
        File.WriteAllText(filePathTrigger, string.Empty);

        // Create or append to the CSV file
        using (StreamWriter writer = new StreamWriter(filePathTrigger))
        {
            // Write header if the file is newly created
            if (writer.BaseStream.Length == 0)
            {
                writer.WriteLine("Frame;Time;RealWorldTime;Trigger");
            }

            // Write each FrameInfo entry as a new line in the CSV file
            foreach (TriggerInfo triggerInfo in triggerInfoList)
            {
                string line = string.Format("{0};{1};{2};{3}",
                    triggerInfo.frame, triggerInfo.time, triggerInfo.realWorldTime, triggerInfo.value);
                writer.WriteLine(line);
            }

            // add a blanck line at the end
            writer.WriteLine();

        }
    }


    /*
    private void SetObjectVisibility(GameObject obj, bool isVisible)
    {
        SkinnedMeshRenderer skinnedRenderer = obj.GetComponent<SkinnedMeshRenderer>();

        if (skinnedRenderer != null)
        {
            skinnedRenderer.enabled = isVisible; // Toggle the SkinnedMeshRenderer component
        }

        // Recursively check children
        foreach (Transform child in obj.transform)
        {
            SetObjectVisibility(child.gameObject, isVisible);
        }
    }

    */

    private void SetObjectVisibility(GameObject obj, bool isVisible)
    {
        Renderer objectRenderer = obj.GetComponent<Renderer>();

        if (objectRenderer != null)
        {
            objectRenderer.enabled = isVisible; // Toggle the SkinnedMeshRenderer component
        }

        // Recursively check children
        foreach (Transform child in obj.transform)
        {
            SetObjectVisibility(child.gameObject, isVisible);
        }
    }

    private void SetInvisiblePageObjects(int pageIndex, bool isVisible)
    {
        foreach (GameObject obj in pages[pageIndex].objectsOnPage)
        {
            SetObjectVisibility(obj, isVisible);
        }
    }

    private void SendTTL(int pageIndex)
    {
        byte triggerValue = triggerSenderDict[pageIndex];
        //UnityEngine.Debug.Log("TTL pulse value is: " + triggerValue);
        byte[] data = { triggerValue }; // Set Bit 0x01
        TriggerBox.Write(data, 0, 1);
        Thread.Sleep(10); // Maintain the signal for a short period

        data[0] = 0x00; // Reset Bit 0
        TriggerBox.Write(data, 0, 1);
        Thread.Sleep(10); // Add a small delay to allow data to loop back

        // Read the buffer
        /*
        if (TriggerBox.BytesToRead > 0)
        {
            byte[] buffer = new byte[TriggerBox.BytesToRead];
            TriggerBox.Read(buffer, 0, buffer.Length);
            Debug.Log("Data received: " + BitConverter.ToString(buffer));
        }
        else
        {
            Debug.Log("No data was read.");
        }
        */
        UnityEngine.Debug.Log("TTL pulse sent!");
    }






    //************* functions for initializing ***************************
    void InitializePages(List<float> pageDurations, List<int> pageLinksPost, List<int> pageLinksPre)
    {
        for (int i = 0; i < pageDurations.Count; i++)
        {
            pages[i].currentPageIndex = i; // Set currentPageIndex to the index value of the page
            pages[i].pageDuration = pageDurations[i]; // Set the length for each page
            pages[i].prePageIndex = pageLinksPre[i];
            pages[i].postPageIndex = pageLinksPost[i]; // Set the links for each page
        }
    }

    void InitializeConditionNames(List<int> page4rand)
    {
        conditionOrderList = new List<int>(page4rand); // add a new 999 item to the rand4page list, the last cross only show score but not condition (because the experimental randomization of conditions is finished)
        conditionOrderList.Add(999);
    }


    void InitializeRun(int RunNum)
    {
        //page4rand = page4randDict[RunNum];
        page4rand = new List<int>(page4randDict[RunNum]);
    }


}

