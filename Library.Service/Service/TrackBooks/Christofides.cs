using Library.Core.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Service.Service.TrackBooks
{
    public class Christofides
    {
        static int[][] createDistanceMatrix(List<Vertex> vertexes )
        {
            int n = vertexes.Count;
            int[][] distMatrix = new int[n+1][];
            
            for (int i =0; i < n+1; i++)
            {
                distMatrix[i] = new int[n+1];
            }
            for (int i = 1; i < n + 1; i++)
            {
                distMatrix[i][0] = vertexes[i - 1].current.Id;
                distMatrix[0][i] = vertexes[i - 1].current.Id;
            }
            for (int i = 1; i < n+1; i++)
            {
                int cnt = vertexes[i-1].edges.Length;
                distMatrix[i][i] = 0;
                for (int j = 0; j < cnt; j++)
                {
                    int vertexId = vertexes[i-1].edges[j].n.Id;
                    int index = 0;
                    for (int k = 1; k < n+1; k++)
                    {
                        if (distMatrix[0][k] == vertexId)
                        {
                            index= k; 
                            break;
                        }
                    }
                    distMatrix[i][index] = vertexes[i-1].edges[j].dist;
                }
            }
            int[][] MatrixDist = new int[n][];
            for (int i = 0; i < n; i++)
            {
                MatrixDist[i] = new int[n];
            }
            for (int i = 0; i < n-1; i++)
            {
                for (int j = 0; j < n-1 ; j++)
                {
                    MatrixDist[i][j] = distMatrix[i + 1][j + 1];
                }
            }
            return MatrixDist;
        }

        static int[][][] createList(int[][] cost)
        {
            int n = cost.Length; // מספר הצמתים בגרף
            List<int[]>[] adj = new List<int[]>[n]; // יצירת מערך של רשימות סמיכות

            for (int u = 0; u < n; u++)
            {
                adj[u] = new List<int[]>(); // אתחול רשימת הסמיכות לצומת u
                for (int v = 0; v < n; v++)
                {
                    if (cost[u][v] == 0) continue; // אם אין קשת בין u ל-v, דלג עליה
                                                   // הוספת הקשת לרשימת הסמיכות של u
                    adj[u].Add(new int[] { v, cost[u][v] });
                }
            }

            int[][][] adjArr = new int[n][][]; // יצירת מערך להחזרה
            for (int u = 0; u < n; u++)
            {
                adjArr[u] = adj[u].ToArray(); // המרת רשימות למערכים
            }
            return adjArr; // החזרת רשימת הסמיכות
        }

        static int[][] findMST(int[][][] adj, ref int mstCost)
        {
            int n = adj.Length; // קבלת מספר הצמתים בגרף
            bool[] visited = new bool[n]; // מערך לסימון צמתים שביקרו
            List<int[]> mstEdges = new List<int[]>(); // רשימה לאחסון קשתות של עץ הפורש
            var comparer = Comparer<int[]>.Create((a, b) => a[0].CompareTo(b[0]));
            SortedSet<int[]> pq = new SortedSet<int[]>(comparer); // תור קדימויות לניהול הקשתות לפי משקל

            pq.Add(new int[] { 0, 0, -1 }); // הוספת צומת התחלתי לתור הקדימויות

            while (pq.Count > 0)
            { // כל עוד יש צמתים בתור
                int[] current = pq.Min; // קבלת הקשת עם המשקל המינימלי
                pq.Remove(current); // הסרת הקשת מהתור

                int u = current[1]; // הצומת של הקשת
                int weight = current[0]; // משקל הקשת
                int parent = current[2]; // ההורה של הצומת

                if (visited[u]) continue; // אם הצומת כבר ביקר, דלג עליו

                mstCost += weight; // הוספת משקל הקשת לעלות כוללת של עץ הפורש
                visited[u] = true; // סימון הצומת כביקור

                if (parent != -1)
                { // אם יש הורה
                    mstEdges.Add(new int[] { u, parent, weight }); // הוספת הקשת לרשימת קשתות עץ הפורש
                }

                // הוספת כל השכנים של הצומת לתור קדימויות
                foreach (int[] neighbor in adj[u])
                {
                    int v = neighbor[0];
                    if (v == parent) continue;
                    int w = neighbor[1];
                    if (!visited[v])
                    {
                        pq.Add(new int[] { w, v, u });
                    }
                }
            }
            return mstEdges.ToArray(); // החזרת רשימת קשתות עץ הפורש
        }

        static int[][] findMinimumMatching(int[][][] adj, int[] oddNodes)
        {
            List<int[]> matchingEdges = new List<int[]>(); // רשימה לאחסון קשתות התאמה
            if (oddNodes.Length == 0) return matchingEdges.ToArray(); // אם אין צמתים עם מעלה אי-זוגית, החזר רשימה ריקה
            List<int[]> candidateEdges = new List<int[]>(); // רשימה לאחסון קשתות מועמדות להתאמה

            // לולאה על כל זוגות הצמתים עם מעלה אי-זוגית
            for (int i = 0; i < oddNodes.Length; i++)
            {
                int u = oddNodes[i]; // צומת ראשון בזוג
                for (int j = i + 1; j < oddNodes.Length; j++)
                { // לולאה על הצומת השני בזוג
                    int v = oddNodes[j];
                    // חיפוש קשת בין u ל-v
                    foreach (int[] neighbor in adj[u])
                    {
                        if (neighbor[0] == v)
                        {
                            candidateEdges.Add(new int[] { u, v, neighbor[1] }); // הוספת הקשת לרשימת המועמדים
                            break;
                        }
                    }
                }
            }

            // מיון רשימת הקשתות המועמדות לפי משקל
            candidateEdges.Sort((a, b) => a[2].CompareTo(b[2]));
            HashSet<int> matched = new HashSet<int>(); // קבוצה לשמירת הצמתים שכבר הותאמו

            // לולאה למציאת התאמה מינימלית
            foreach (int[] e in candidateEdges)
            {
                if (!matched.Contains(e[0]) && !matched.Contains(e[1]))
                { // בדיקה ששני הצמתים עדיין לא הותאמו
                    matchingEdges.Add(e); // הוספת הקשת לרשימת התאמות
                    matched.Add(e[0]); // סימון הצומת כהותאם
                    matched.Add(e[1]);
                }
                if (matched.Count == oddNodes.Length) break; // אם כל הצמתים הותאמו, צא מהלולאה
            }

            return matchingEdges.ToArray(); // החזרת רשימת הקשתות שהותאמו
        }

        static void eulerianCircuit(int[][][] adj, int u, List<int> tour, bool[] visited, int parent)
        {
            visited[u] = true; // סימון הצומת כביקור
            tour.Add(u); // הוספת הצומת למעגל האוילריאני

            // לולאה על כל שכני הצומת
            foreach (int[] neighbor in adj[u])
            {
                int v = neighbor[0]; // הצומת השכן
                if (v == parent) continue; // אם השכן הוא ההורה, דלג עליו

                if (!visited[v])
                { // אם השכן לא ביקר
                    eulerianCircuit(adj, v, tour, visited, u); // קריאה רקורסיבית לבניית המעגל
                }
            }
        }

        static int[][] approximateTSP(int[][][] adj)
        {
            int n = adj.Length; // מספר הצמתים בגרף
            int mstCost = 0; // העלות הכוללת של עץ הפורש (מתחילה מ-0)
            int[][] mstEdges = findMST(adj, ref mstCost); // מציאת עץ פורש מינימלי ועדכון עלותו

            int[] degrees = new int[n]; // מערך לספירת מעלות הצמתים
            List<int[]>[] mstAdj = new List<int[]>[n]; // יצירת רשימת סמיכות לעץ הפורש
            for (int i = 0; i < n; i++)
            {
                mstAdj[i] = new List<int[]>(); // אתחול רשימות פנימיות
            }

            // עדכון רשימת סמיכות ומעלות הצמתים בהתאם לעץ הפורש
            foreach (int[] e in mstEdges)
            {
                mstAdj[e[0]].Add(new int[] { e[1], e[2] });
                mstAdj[e[1]].Add(new int[] { e[0], e[2] });
                degrees[e[0]]++;
                degrees[e[1]]++;
            }

            List<int> oddNodesList = new List<int>(); // רשימה לצמתים עם מעלה אי-זוגית
            for (int i = 0; i < n; i++)
            {
                if (degrees[i] % 2 != 0)
                { // אם המעלה אי-זוגית
                    oddNodesList.Add(i); // הוספה לרשימה
                }
            }

            int[] oddNodes = oddNodesList.ToArray(); // המרה למערך
            int[][] matchingEdges = findMinimumMatching(adj, oddNodes); // מציאת תאמה מינימלית לצמתים עם מעלה אי-זוגית

            //int[][][] multigraphAdj = new int[n][][]; // יצירת מבנה נתונים לגרף מולטיגרף
            List<List<int[]>> multigraphAdj = new List<List<int[]>>();
            for (int i = 0; i < n; i++)
            {
                multigraphAdj.Add(new List<int[]>());
            }
            for (int i = 0; i < n; i++)
            {
                multigraphAdj[i] = mstAdj[i]; // העתקת עץ הפורש למולטיגרף
            }

            // הוספת הקשתות מהתאמה למולטיגרף
            foreach (int[] e in matchingEdges)
            {
                multigraphAdj[e[0]].Add(new int[] { e[1], e[2] });
                multigraphAdj[e[1]].Add(new int[] { e[0], e[2] });
            }
            int numN= multigraphAdj.Count;
            int[][][] graphArray = new int[n][][];

            for (int i = 0; i < n; i++)
            {
                graphArray[i] = multigraphAdj[i].ToArray();
            }


            List<int> tour = new List<int>(); // רשימה לשמירת המעגל האוילריאני
            bool[] visited = new bool[numN]; // מערך לסימון צמתים שביקרו
            eulerianCircuit(graphArray, 0, tour, visited, -1); // בניית מעגל אוילריאני

            tour.Add(0); // הוספת צומת ההתחלה לסוף המעגל ליצירת מעגל סגור
            List<int[]> tourPath = new List<int[]>(); // רשימה לשמירת המסלול של הסיור

            // יצירת מסלול הסיור מהמעגל האוילריאני
            for (int i = 0; i < tour.Count-1 ; i++)
            {
                int u = tour[i];
                int v = tour[i + 1];
                int weight = 0;
                foreach (int[] neighbor in adj[u])
                {
                    if (neighbor[0] == v)
                    {
                        weight = neighbor[1]; // מציאת משקל הקשת בין u ל-v
                        break;//[[u,v,weight],[],[]]
                    }
                }
                tourPath.Add(new int[] { u, v, weight }); // הוספת הקשת למסלול הסיור
            }

            return tourPath.ToArray(); // החזרת המסלול של הסיור
        }

        public Queue<Vertex> tsp(List<Vertex> vertexes)
        {
            int[][] cost = createDistanceMatrix(vertexes);
            int[][][] adj = createList(cost); // יצירת רשימת סמיכות ממטריצת העלויות
            int[][] tspTour = approximateTSP(adj); // ביצוע קירוב לסוחר המסלול
            Queue<Vertex> q=new Queue<Vertex>();
            for (int i = 0; i < tspTour.Length; i++)
            {
                q.Enqueue(vertexes[tspTour[i][0]]);
            }
            return q; // החזרת המסלול
        }


    }
}
